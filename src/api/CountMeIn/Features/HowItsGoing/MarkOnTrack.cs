using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

/// <summary>On track: whenever you like, or as an answer to a reminder. It counts for 7 days.</summary>
public sealed record MarkOnTrack(string CheckId, string? PersonId, string On);

public static class MarkOnTrackSlice
{
    public static Decision Decide(IReadOnlyList<object> history, MarkOnTrack cmd)
    {
        if (history.Count == 0) return Decision.NotFound("No such interest check");
        var me = WhereTheyAre(history, cmd.PersonId);
        if (!me.Committed) return Decision.Conflict("You haven't committed");
        if (me.Completed) return Decision.Conflict("You've already completed it");
        if (me.OnTrackOn == cmd.On) return Decision.Nothing; // already marked today

        return Decision.Accept(new MarkedOnTrack(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), cmd.On));
    }

    /// <summary>The fold this rule needs: has the person committed, have they completed it, and the day they last said on track.</summary>
    private static (bool Committed, bool Completed, string? OnTrackOn) WhereTheyAre(IReadOnlyList<object> history, string? personId)
    {
        var at = (Committed: false, Completed: false, OnTrackOn: (string?)null);
        foreach (var e in history)
            switch (e)
            {
                case Committed c when c.PersonId == personId: at = (true, false, null); break;
                case CommitmentDropped d when d.PersonId == personId: at = (false, false, null); break;
                case MarkedOnTrack t when t.PersonId == personId: at.OnTrackOn = t.On; break;
                case MarkedCompleted m when m.PersonId == personId: at.Completed = true; break;
            }
        return at;
    }
}

public record MarkOnTrackRequest(string? PersonId);

public static class MarkOnTrackEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/on-track", Handle);

    private static async Task<IResult> Handle(string checkId, MarkOnTrackRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new MarkOnTrack(checkId, req.PersonId, Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => MarkOnTrackSlice.Decide(history, cmd));
        return d.ToResult();
    }
}
