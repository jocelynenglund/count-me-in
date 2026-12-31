using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

/// <summary>Committed is everyone; OnTrack and Completed are parts of it. Interested are the ones who haven't committed.</summary>
public sealed record CommitmentMeterView(int Goal, int Committed, int OnTrack, int Completed, int Interested);

/// <summary>Commitment meter: how far everyone has come together. Totals for everyone; nobody is named and the quiet ones aren't counted out.</summary>
public static class CommitmentMeter
{
    public static CommitmentMeterView Project(IReadOnlyList<object> history, string today)
    {
        var goal = 0; var interested = new HashSet<string>();
        var people = new Dictionary<string, (bool Completed, string? OnTrackOn)>();
        foreach (var e in history)
            switch (e)
            {
                case CheckStarted s: goal = s.Goal; break;
                case InterestShown s: interested.Add(s.PersonId); break;
                case InterestWithdrawn w: interested.Remove(w.PersonId); break;
                case Committed c: people[c.PersonId] = (false, null); interested.Remove(c.PersonId); break;
                case CommitmentDropped d: people.Remove(d.PersonId); interested.Remove(d.PersonId); break;
                case MarkedOnTrack t when people.ContainsKey(t.PersonId): people[t.PersonId] = (false, t.On); break;
                case MarkedCompleted m when people.ContainsKey(m.PersonId): people[m.PersonId] = (true, null); break;
            }
        return new(goal, people.Count, people.Values.Count(p => !p.Completed && StillCounts(p.OnTrackOn, today)), people.Values.Count(p => p.Completed), interested.Count);
    }

    /// <summary>On track counts for 7 days, the day itself included. After that they are quiet, never behind.</summary>
    private static bool StillCounts(string? on, string today) =>
        on is not null && DateOnly.ParseExact(on, "yyyy-MM-dd").AddDays(7) > DateOnly.ParseExact(today, "yyyy-MM-dd");

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/commitment-meter", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        return Results.Ok(Project(history, Ids.Today()));
    }
}
