using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CountMeIn.Features.RemindMe;

/// <summary>Notes that a day's reminder goes out, before it does: two copies of the host can overlap, and one reminder too few beats two.</summary>
public sealed record SendReminder(string CheckId, string PersonId, string Date);

public static class SendReminderSlice
{
    public static Decision Decide(IReadOnlyList<object> history, SendReminder cmd) =>
        history.OfType<ReminderSent>().Any(s => s.PersonId == cmd.PersonId && s.Date == cmd.Date)
            ? Decision.Nothing // already sent today
            : Decision.Accept(new ReminderSent(cmd.CheckId, cmd.PersonId, cmd.Date));
}

/// <summary>
/// The clock. Every minute it looks at the checks someone has a notification address for (a file each, so no other check is ever
/// read), and sends what Reminders to send lists, one at a time.
/// </summary>
public sealed class ReminderClock(ILockingEventStore store, IPushSender sender, ReminderAddresses addresses, TimeProvider clock, ILogger<ReminderClock> log) : BackgroundService
{
    public const string Question = "Have you completed it, or are you on track?";

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(30), ct); // the host is busy when it starts
            while (!ct.IsCancellationRequested)
            {
                try { await Tick(ct); }
                catch (Exception e) when (e is not OperationCanceledException) { log.LogWarning("Reminders: a round failed: {Type}", e.GetType().Name); }
                await Task.Delay(TimeSpan.FromMinutes(1), ct);
            }
        }
        catch (OperationCanceledException) { }
    }

    /// <summary>One round. Public so a test can run it without waiting for the clock.</summary>
    public async Task Tick(CancellationToken ct)
    {
        foreach (var checkId in addresses.Checks())
        {
            try { await Check(checkId, ct); }
            catch (Exception e) when (e is not OperationCanceledException) { log.LogWarning("Reminders: one check failed: {Type}", e.GetType().Name); } // the others still go out
        }
    }

    private async Task Check(string checkId, CancellationToken ct)
    {
        var history = CheckStore.Unwrap(await CheckStore.Read(store, checkId));
        var title = history.OfType<CheckStarted>().FirstOrDefault()?.Title ?? "Count me in";
        foreach (var row in RemindersToSend.Project(history, clock.GetUtcNow()))
        {
            ct.ThrowIfCancellationRequested();
            if (addresses.Find(checkId, row.PersonId) is not { } address) continue;
            var d = await CheckStore.Execute(store, checkId, h => SendReminderSlice.Decide(h, new SendReminder(checkId, row.PersonId, row.Date)));
            if (d.Events.Count == 0) continue; // the other copy of the host has it

            var note = new PushNote(title, Question, $"/?c={checkId}");
            var outcome = await sender.Send(address, note, ct);
            for (var again = 0; outcome == PushOutcome.Retry && again < 2; again++) { await Task.Delay(TimeSpan.FromSeconds(2), ct); outcome = await sender.Send(address, note, ct); }
            if (outcome == PushOutcome.Gone)
            {
                // The browser took the address back, so the page shouldn't say that reminders are on.
                await CheckStore.Execute(store, checkId, h => StopRemindersSlice.Decide(h, new StopReminders(checkId, row.PersonId)));
                addresses.Forget(checkId, row.PersonId);
            }
            log.LogInformation("Reminder: {Outcome}", outcome); // never the address or the person
            await Task.Delay(TimeSpan.FromMilliseconds(100), ct);
        }
    }
}
