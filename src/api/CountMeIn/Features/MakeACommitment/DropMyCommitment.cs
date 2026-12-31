using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

/// <summary>Not any more. No reason asked. It also stops the reminders.</summary>
public sealed record DropMyCommitment(string CheckId, string? PersonId, string On);

public static class DropMyCommitmentSlice
{
    public static Decision Decide(IReadOnlyList<object> history, DropMyCommitment cmd)
    {
        if (history.Count == 0) return Decision.NotFound("No such interest check");
        if (!HasCommitted(history, cmd.PersonId)) return Decision.Conflict("You haven't committed");

        return Decision.Accept(new CommitmentDropped(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), cmd.On));
    }

    /// <summary>The fold this rule needs: has the person committed, and not dropped it since?</summary>
    private static bool HasCommitted(IReadOnlyList<object> history, string? personId)
    {
        var has = false;
        foreach (var e in history)
            if (e is Committed c && c.PersonId == personId) has = true;
            else if (e is CommitmentDropped d && d.PersonId == personId) has = false;
        return has;
    }
}

public record DropMyCommitmentRequest(string? PersonId);

public static class DropMyCommitmentEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/drop", Handle);

    private static async Task<IResult> Handle(string checkId, DropMyCommitmentRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store, ReminderAddresses addresses)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new DropMyCommitment(checkId, req.PersonId, Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => DropMyCommitmentSlice.Decide(history, cmd));
        if (d.Accepted) addresses.Forget(checkId, req.PersonId!); // no more reminders, so no more address
        return d.ToResult();
    }
}
