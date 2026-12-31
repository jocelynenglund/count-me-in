using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

public sealed record WhoCommitted(string Name, string Progress);
public sealed record WhoHasCommittedView(bool Commitment, IReadOnlyList<WhoCommitted> People);

/// <summary>Who has committed, in the order they did, and how it goes. Someone without a name is Someone. Owner only.</summary>
public static class WhoHasCommitted
{
    public static WhoHasCommittedView Project(IReadOnlyList<object> history, string today)
    {
        var names = new Dictionary<string, string?>();
        var people = new List<(string Id, bool Completed, string? OnTrackOn)>();
        foreach (var e in history)
            switch (e)
            {
                case InterestShown s: names[s.PersonId] = s.Name; break;
                case NameAdded n: names[n.PersonId] = n.Name; break;
                case InterestWithdrawn w: names.Remove(w.PersonId); break;
                case Committed c: people.Add((c.PersonId, false, null)); break;
                case CommitmentDropped d: people.RemoveAll(p => p.Id == d.PersonId); names.Remove(d.PersonId); break;
                case MarkedOnTrack t: Set(t.PersonId, false, t.On); break;
                case MarkedCompleted m: Set(m.PersonId, true, null); break;
            }
        return new(history.Any(e => e is CommitmentStarted or TurnedIntoACommitment or Committed), people.Select(p =>
            new WhoCommitted(names.GetValueOrDefault(p.Id) ?? "Someone", p.Completed ? "completed" : StillCounts(p.OnTrackOn, today) ? "on track" : "quiet")).ToList());

        void Set(string id, bool completed, string? on)
        {
            var i = people.FindIndex(p => p.Id == id);
            if (i >= 0) people[i] = (id, completed, on);
        }
    }

    /// <summary>On track counts for 7 days, the day itself included. After that they are quiet, never behind.</summary>
    private static bool StillCounts(string? on, string today) =>
        on is not null && DateOnly.ParseExact(on, "yyyy-MM-dd").AddDays(7) > DateOnly.ParseExact(today, "yyyy-MM-dd");

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/who-has-committed", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        var owner = history.OfType<CheckStarted>().FirstOrDefault()?.OwnerKeyHash;
        if (!Ids.OwnerKeyMatches(http.Headers[Ids.OwnerKeyHeader].ToString(), owner))
            return Results.Json(new { error = "Only the owner can see this" }, statusCode: 403);
        return Results.Ok(Project(history, Ids.Today()));
    }
}
