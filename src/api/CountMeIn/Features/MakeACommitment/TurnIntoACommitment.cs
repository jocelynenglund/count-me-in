using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

/// <summary>Owner only. Nobody is committed by it: those already in are asked. OwnerKey is what the caller sent (the raw key); the stream holds only its hash.</summary>
public sealed record TurnIntoACommitment(string CheckId, string? OwnerKey, string Today);

public static class TurnIntoACommitmentSlice
{
    public static Decision Decide(IReadOnlyList<object> history, TurnIntoACommitment cmd)
    {
        var started = history.OfType<CheckStarted>().FirstOrDefault();
        if (started is null) return Decision.NotFound("No such interest check");
        if (!Ids.OwnerKeyMatches(cmd.OwnerKey, started.OwnerKeyHash)) return Decision.Forbidden("Only the owner can do this");
        if (history.OfType<InterestCheckClosed>().Any()) return Decision.Conflict("This interest check has closed");
        if (history.Any(e => e is CommitmentStarted or TurnedIntoACommitment)) return Decision.Nothing; // it already is one

        return Decision.Accept(new TurnedIntoACommitment(cmd.CheckId, cmd.Today));
    }
}

public static class TurnIntoACommitmentEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/commitment", Handle);

    // No body parameter on purpose: the owner key rides in a header, so an empty POST is fine.
    private static async Task<IResult> Handle(string checkId, HttpRequest http, WriteLimits limits, ILockingEventStore store)
    {
        var ctx = http.HttpContext;
        if (limits.Check(ctx, WriteGroup.OwnerCommand) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new TurnIntoACommitment(checkId, http.Headers[Ids.OwnerKeyHeader].ToString(), Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => TurnIntoACommitmentSlice.Decide(history, cmd));
        return d.ToResult();
    }
}
