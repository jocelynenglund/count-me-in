using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.RemindMe;

/// <summary>No more reminders. The person stays committed.</summary>
public sealed record StopReminders(string CheckId, string? PersonId);

public static class StopRemindersSlice
{
    public static Decision Decide(IReadOnlyList<object> history, StopReminders cmd) =>
        HasReminders(history, cmd.PersonId) ? Decision.Accept(new RemindersStopped(cmd.CheckId, cmd.PersonId!)) : Decision.Nothing; // no reminders to stop

    /// <summary>The fold this rule needs: are there reminders to stop?</summary>
    private static bool HasReminders(IReadOnlyList<object> history, string? personId)
    {
        var has = false;
        foreach (var e in history)
            if (e is RemindersChosen r && r.PersonId == personId) has = true;
            else if (e is RemindersStopped s && s.PersonId == personId || e is CommitmentDropped d && d.PersonId == personId || e is MarkedCompleted m && m.PersonId == personId) has = false;
        return has;
    }
}

public record StopRemindersRequest(string? PersonId);

public static class StopRemindersEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/reminders/stop", Handle);

    private static async Task<IResult> Handle(string checkId, StopRemindersRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store, ReminderAddresses addresses)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        if (!Ids.IsValidId(req.PersonId)) return Results.BadRequest(new { error = "invalid personId" });
        var d = await CheckStore.Execute(store, checkId, history => StopRemindersSlice.Decide(history, new StopReminders(checkId, req.PersonId)));
        addresses.Forget(checkId, req.PersonId!);
        return d.ToResult();
    }
}
