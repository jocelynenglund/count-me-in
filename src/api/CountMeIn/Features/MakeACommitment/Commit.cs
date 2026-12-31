using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

/// <summary>I commit: one tap, no name asked (Add my name comes after).</summary>
public sealed record Commit(string CheckId, string? PersonId, string On);

public static class CommitSlice
{
    public static Decision Decide(IReadOnlyList<object> history, Commit cmd)
    {
        if (history.Count == 0) return Decision.NotFound("No such interest check");
        if (!history.Any(e => e is CommitmentStarted or TurnedIntoACommitment)) return Decision.Conflict("This one only asks who's interested");
        if (history.OfType<InterestCheckClosed>().Any()) return Decision.Conflict("This commitment has closed");
        if (!Ids.IsValidId(cmd.PersonId)) return Decision.Invalid("invalid personId");
        if (HasCommitted(history, cmd.PersonId)) return Decision.Conflict("You've already committed");

        return Decision.Accept(new Committed(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), cmd.On));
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

public record CommitRequest(string? PersonId);

public static class CommitEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/commit", Handle);

    private static async Task<IResult> Handle(string checkId, CommitRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new Commit(checkId, req.PersonId, Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => CommitSlice.Decide(history, cmd));
        return d.ToResult();
    }
}
