using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

/// <summary>Completed: the person decides when. They stay counted, and the reminders stop.</summary>
public sealed record MarkCompleted(string CheckId, string? PersonId, string On);

public static class MarkCompletedSlice
{
    public static Decision Decide(IReadOnlyList<object> history, MarkCompleted cmd)
    {
        if (history.Count == 0) return Decision.NotFound("No such interest check");
        var me = WhereTheyAre(history, cmd.PersonId);
        if (!me.Committed) return Decision.Conflict("You haven't committed");
        if (me.Completed) return Decision.Conflict("You've already completed it");

        return Decision.Accept(new MarkedCompleted(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), cmd.On));
    }

    /// <summary>The fold this rule needs: has the person committed, have they completed it.</summary>
    private static (bool Committed, bool Completed) WhereTheyAre(IReadOnlyList<object> history, string? personId)
    {
        var at = (Committed: false, Completed: false);
        foreach (var e in history)
            switch (e)
            {
                case Committed c when c.PersonId == personId: at = (true, false); break;
                case CommitmentDropped d when d.PersonId == personId: at = (false, false); break;
                case MarkedCompleted m when m.PersonId == personId: at.Completed = true; break;
            }
        return at;
    }
}

public record MarkCompletedRequest(string? PersonId);

public static class MarkCompletedEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/completed", Handle);

    private static async Task<IResult> Handle(string checkId, MarkCompletedRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store, ReminderAddresses addresses)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new MarkCompleted(checkId, req.PersonId, Ids.Today());
        var d = await CheckStore.Execute(store, checkId, history => MarkCompletedSlice.Decide(history, cmd));
        if (d.Accepted) addresses.Forget(checkId, req.PersonId!); // no more reminders, so no more address
        return d.ToResult();
    }
}
