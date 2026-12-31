using System.Net;
using Shouldly;

namespace CountMeIn.Tests;

public class OneTapTests
{
    [Fact]
    public async Task A_tap_counts_a_name_can_follow_and_only_the_owner_sees_it()
    {
        await using var api = await TestApi.Start();
        var key = await api.StartCheck("demo");
        (await api.Post("checks/demo/tap", new { personId = "p1" })).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await TestApi.Json(await api.Get("checks/demo/views/pitch-count"))).GetProperty("count").GetInt32().ShouldBe(1);
        var place = await TestApi.Json(await api.Get("checks/demo/views/my-place", personId: "p1"));
        place.GetProperty("status").GetString().ShouldBe("in");
        place.TryGetProperty("name", out _).ShouldBeFalse();
        (await (await api.Get("checks/demo/views/whos-in", key)).Content.ReadAsStringAsync()).ShouldContain("Someone");

        (await api.Post("checks/demo/name", new { personId = "p1", name = "Ann Secretname" })).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await TestApi.Json(await api.Get("checks/demo/views/my-place", personId: "p1"))).GetProperty("name").GetString().ShouldBe("Ann Secretname");
        (await (await api.Get("checks/demo/views/whos-in", key)).Content.ReadAsStringAsync()).ShouldContain("Ann Secretname");
        var log = await (await api.Get("checks/demo/events")).Content.ReadAsStringAsync();
        log.ShouldContain("NameAdded");
        log.ShouldNotContain("Secretname");
        log.ShouldNotContain("\"p1\"");
        (await (await api.Get("checks/demo/views/my-place", personId: "p2")).Content.ReadAsStringAsync()).ShouldNotContain("Secretname");
    }

    [Fact]
    public async Task A_stranger_cannot_name_someone_and_a_second_tap_is_refused()
    {
        await using var api = await TestApi.Start();
        await api.StartCheck("demo");
        await api.Post("checks/demo/tap", new { personId = "p1" });
        (await api.Post("checks/demo/tap", new { personId = "p1" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await api.Post("checks/demo/name", new { personId = "p2", name = "Ann" })).StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await api.Post("checks/nope/tap", new { personId = "p1" })).StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }
}
