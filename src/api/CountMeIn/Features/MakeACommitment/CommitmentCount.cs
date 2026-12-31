using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

public sealed record CommitmentCountView(int Committed, int Interested, int Goal, int MeterBoxes, int MeterOn);

/// <summary>Commitment count: how many have committed against the goal, and how many more are interested but haven't. Numbers only.</summary>
public static class CommitmentCount
{
    public static CommitmentCountView Project(IReadOnlyList<object> history)
    {
        var goal = 0; var committed = new HashSet<string>(); var interested = new HashSet<string>();
        foreach (var e in history)
            switch (e)
            {
                case CheckStarted s: goal = s.Goal; break;
                case InterestShown s: interested.Add(s.PersonId); break;
                case InterestWithdrawn w: interested.Remove(w.PersonId); break;
                case Committed c: committed.Add(c.PersonId); interested.Remove(c.PersonId); break;
                case CommitmentDropped d: committed.Remove(d.PersonId); interested.Remove(d.PersonId); break;
            }
        var boxes = Math.Clamp(goal, 0, 10);
        var on = goal <= 0 ? 0 : Math.Min(boxes, Math.Max(committed.Count > 0 ? 1 : 0, (int)Math.Round((double)committed.Count / goal * boxes, MidpointRounding.AwayFromZero)));
        return new(committed.Count, interested.Count, goal, boxes, on);
    }

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/commitment-count", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        return Results.Ok(Project(history));
    }
}
