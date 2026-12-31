using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

public sealed record ProgressTogetherView(int OnTrack, int Completed);

/// <summary>Progress together: totals for everyone. The quiet ones aren't mentioned, and nobody is named.</summary>
public static class ProgressTogether
{
    public static ProgressTogetherView Project(IReadOnlyList<object> history, string today)
    {
        var people = new Dictionary<string, (bool Completed, string? OnTrackOn)>();
        foreach (var e in history)
            switch (e)
            {
                case Committed c: people[c.PersonId] = (false, null); break;
                case CommitmentDropped d: people.Remove(d.PersonId); break;
                case MarkedOnTrack t when people.ContainsKey(t.PersonId): people[t.PersonId] = (false, t.On); break;
                case MarkedCompleted m when people.ContainsKey(m.PersonId): people[m.PersonId] = (true, null); break;
            }
        return new(people.Values.Count(p => !p.Completed && StillCounts(p.OnTrackOn, today)), people.Values.Count(p => p.Completed));
    }

    /// <summary>On track counts for 7 days, the day itself included. After that they are quiet, never behind.</summary>
    private static bool StillCounts(string? on, string today) =>
        on is not null && DateOnly.ParseExact(on, "yyyy-MM-dd").AddDays(7) > DateOnly.ParseExact(today, "yyyy-MM-dd");

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/progress-together", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        return Results.Ok(Project(history, Ids.Today()));
    }
}
