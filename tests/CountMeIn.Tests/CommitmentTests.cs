using System.Net;
using System.Text.Json;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using EventStore.Core;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace CountMeIn.Tests;

public class CommitmentTests
{
    sealed class FakeSender(PushOutcome outcome = PushOutcome.Sent) : IPushSender
    {
        public List<(PushAddress To, PushNote Note)> Sent { get; } = [];
        public Task<PushOutcome> Send(PushAddress address, PushNote note, CancellationToken ct) { Sent.Add((address, note)); return Task.FromResult(outcome); }
    }

    sealed class At(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }

    static object Address(string endpoint = "https://fcm.googleapis.com/fcm/send/abc") => new { endpoint, keys = new { p256dh = "BKey", auth = "secret" } };
    static object EveryDay(string time, object? address = null, string personId = "p1") => new { personId, howOften = "every day", time, timeZone = "UTC", subscription = address ?? Address() };

    static async Task<string> StartCommitment(TestApi api, string id = "run")
    {
        var res = await api.Post("commitments", new { checkId = id, title = "Run 5 km", pitch = "", goal = 2 });
        res.StatusCode.ShouldBe(HttpStatusCode.OK);
        return (await TestApi.Json(res)).GetProperty("ownerKey").GetString()!;
    }

    static async Task Ok(Task<HttpResponseMessage> call) { var r = await call; r.StatusCode.ShouldBe(HttpStatusCode.OK, await r.Content.ReadAsStringAsync()); }
    static async Task<JsonElement> View(TestApi api, string view, string check = "run", string? person = "p1", string? key = null) => await TestApi.Json(await api.Get($"checks/{check}/views/{view}", key, person));
    static ReminderClock Clock(TestApi api, IPushSender sender, DateTimeOffset now) => new(api.Service<ILockingEventStore>(), sender, api.Service<ReminderAddresses>(), new At(now), NullLogger<ReminderClock>.Instance);

    [Fact]
    public async Task Start_commit_name_on_track_completed()
    {
        await using var api = await TestApi.Start();
        var key = await StartCommitment(api);
        (await View(api, "my-place")).GetProperty("status").GetString().ShouldBe("commitment");
        await Ok(api.Post("checks/run/commit", new { personId = "p1" }));
        await Ok(api.Post("checks/run/name", new { personId = "p1", name = "Ann Secretname" }));
        await Ok(api.Post("checks/run/on-track", new { personId = "p1" }));
        await Ok(api.Post("checks/run/on-track", new { personId = "p1" })); // twice is fine
        (await View(api, "my-commitment")).GetProperty("name").GetString().ShouldBe("Ann Secretname");
        (await View(api, "progress-together")).GetProperty("onTrack").GetInt32().ShouldBe(1);
        await Ok(api.Post("checks/run/completed", new { personId = "p1" }));
        (await View(api, "my-progress")).GetProperty("progress").GetString().ShouldBe("completed");
        (await View(api, "who-has-committed", key: key)).GetProperty("people")[0].GetProperty("name").GetString().ShouldBe("Ann Secretname");
        (await api.Get("checks/run/views/who-has-committed")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        foreach (var open in new[] { "events", "views/commitment-count", "views/progress-together", "views/pitch-card" })
        {
            var text = await (await api.Get($"checks/run/{open}")).Content.ReadAsStringAsync();
            text.ShouldNotContain("Secretname"); text.ShouldNotContain("\"p1\"");
        }
        await Ok(api.Post("checks/run/close", null, key)); // closing works as for any check
        await Ok(api.Post("checks/run/drop", new { personId = "p1" }));
    }

    [Fact]
    public async Task Turning_an_interest_check_commits_nobody()
    {
        await using var api = await TestApi.Start();
        var key = await api.StartCheck("demo");
        await api.Join("demo", "p1", "Ann");
        (await api.Post("checks/demo/commit", new { personId = "p1" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await api.Post("checks/demo/commitment", null, "wrong")).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        await Ok(api.Post("checks/demo/commitment", null, key));
        var count = await View(api, "commitment-count", "demo");
        (count.GetProperty("committed").GetInt32(), count.GetProperty("interested").GetInt32()).ShouldBe((0, 1));
        (await View(api, "my-commitment", "demo")).GetProperty("status").GetString().ShouldBe("interested");
        (await api.Post("checks/demo/interest", new { personId = "p2", name = "Bo" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        await Ok(api.Post("checks/demo/commit", new { personId = "p1" }));
        (await View(api, "my-commitment", "demo")).GetProperty("name").GetString().ShouldBe("Ann");
    }

    [Fact]
    public async Task The_clock_sends_one_reminder_a_day_and_the_address_stays_out_of_the_events()
    {
        var sender = new FakeSender();
        await using var api = await TestApi.Start(sender: sender);
        await StartCommitment(api);
        await Ok(api.Post("checks/run/commit", new { personId = "p1" }));
        await Ok(api.Post("checks/run/reminders", EveryDay("08:00")));
        (await api.RawStream("run")).ShouldNotContain("fcm.googleapis.com");
        api.AddressFiles.Length.ShouldBe(1);

        var tomorrow8 = new DateTimeOffset(DateTime.UtcNow.Date.AddDays(1).AddHours(8), TimeSpan.Zero);
        await Clock(api, sender, tomorrow8.AddMinutes(-1)).Tick(default);
        sender.Sent.ShouldBeEmpty();
        await Clock(api, sender, tomorrow8).Tick(default);
        await Clock(api, sender, tomorrow8.AddMinutes(1)).Tick(default);
        var (to, note) = sender.Sent.ShouldHaveSingleItem();
        to.Endpoint.ShouldBe("https://fcm.googleapis.com/fcm/send/abc");
        note.ShouldBe(new PushNote("Run 5 km", "Have you completed it, or are you on track?", "/?c=run"));
        await Clock(api, sender, tomorrow8.AddDays(1)).Tick(default);
        sender.Sent.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData("reminders/stop")]
    [InlineData("drop")]
    [InlineData("completed")]
    public async Task Stopping_dropping_or_completing_deletes_the_address(string how)
    {
        await using var api = await TestApi.Start();
        await StartCommitment(api);
        await Ok(api.Post("checks/run/commit", new { personId = "p1" }));
        await Ok(api.Post("checks/run/reminders", EveryDay("08:00")));
        await Ok(api.Post($"checks/run/{how}", new { personId = "p1" }));
        api.AddressFiles.ShouldBeEmpty();
        (await View(api, "my-reminders")).GetProperty("status").GetString().ShouldNotBe("on");
    }

    [Fact]
    public async Task An_address_the_browser_took_back_turns_the_reminders_off()
    {
        var sender = new FakeSender(PushOutcome.Gone);
        await using var api = await TestApi.Start(sender: sender);
        await StartCommitment(api);
        await Ok(api.Post("checks/run/commit", new { personId = "p1" }));
        await Ok(api.Post("checks/run/reminders", EveryDay("08:00")));
        await Clock(api, sender, new DateTimeOffset(DateTime.UtcNow.Date.AddDays(1).AddHours(8), TimeSpan.Zero)).Tick(default);
        (await View(api, "my-reminders")).GetProperty("status").GetString().ShouldBe("off");
        api.AddressFiles.ShouldBeEmpty();
    }

    [Theory]
    [InlineData("https://evil.example/x")]
    [InlineData("http://fcm.googleapis.com/x")]
    [InlineData("https://fcm.googleapis.com:8080/x")]
    [InlineData("https://fcm.googleapis.com.evil.example/x")]
    [InlineData("https://fcm.googleapis.com@evil.example/x")]
    [InlineData("https://127.0.0.1/x")]
    public async Task Only_the_browsers_own_services_are_sent_to(string endpoint)
    {
        await using var api = await TestApi.Start();
        await StartCommitment(api);
        await Ok(api.Post("checks/run/commit", new { personId = "p1" }));
        (await api.Post("checks/run/reminders", EveryDay("08:00", Address(endpoint)))).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        api.AddressFiles.ShouldBeEmpty();
    }

    [Fact]
    public async Task Without_an_address_or_a_commitment_there_are_no_reminders()
    {
        await using var api = await TestApi.Start();
        await StartCommitment(api);
        (await api.Post("checks/run/reminders", new { personId = "p1", howOften = "every day", time = "08:00", timeZone = "UTC" })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await api.Post("checks/run/reminders", EveryDay("08:00"))).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await api.Post("checks/run/reminders/stop", new { personId = "../x" })).StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        api.AddressFiles.ShouldBeEmpty();
    }

    [Fact]
    public async Task The_notification_key_is_made_once_and_only_its_public_half_leaves()
    {
        await using var api = await TestApi.Start();
        var a = (await TestApi.Json(await api.Get("push-key"))).GetProperty("publicKey").GetString()!;
        a.Length.ShouldBe(87);
        (await (await api.Get("push-key")).Content.ReadAsStringAsync()).ShouldBe($"{{\"publicKey\":\"{a}\"}}");
    }
}
