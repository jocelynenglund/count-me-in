using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.ShowInterest;

/// <summary>Count me in with one tap: no name asked. The check shown in a frame uses it; the pitch page still asks for a name.</summary>
public sealed record CountMeInWithOneTap(string CheckId, string? PersonId, string Today);

public static class CountMeInWithOneTapSlice
{
    public static Decision Decide(IReadOnlyList<object> history, CountMeInWithOneTap cmd)
    {
        if (!history.OfType<CheckStarted>().Any()) return Decision.NotFound("No such interest check");
        if (history.OfType<InterestCheckClosed>().Any()) return Decision.Conflict("This interest check has closed");
        if (history.Any(e => e is CommitmentStarted or TurnedIntoACommitment)) return Decision.Conflict("This is a commitment now. Open the page again to commit.");
        if (!Ids.IsValidId(cmd.PersonId)) return Decision.Invalid("invalid personId");
        if (IsIn(history, cmd.PersonId!)) return Decision.Conflict("You're already counted in");

        return Decision.Accept(new InterestShown(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), null, null, cmd.Today));
    }

    /// <summary>The fold this rule needs: is the person in now (their latest show or withdraw decides)?</summary>
    private static bool IsIn(IReadOnlyList<object> history, string personId)
    {
        var isIn = false;
        foreach (var e in history)
        {
            if (e is InterestShown s && s.PersonId == personId) isIn = true;
            else if (e is InterestWithdrawn w && w.PersonId == personId) isIn = false;
        }
        return isIn;
    }
}

public record CountMeInWithOneTapRequest(string? PersonId);

public static class CountMeInWithOneTapEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/tap", Handle);

    private static async Task<IResult> Handle(string checkId, CountMeInWithOneTapRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new CountMeInWithOneTap(checkId, req.PersonId, Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => CountMeInWithOneTapSlice.Decide(history, cmd));
        return d.ToResult();
    }
}
