using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.HowItsGoing;

public sealed record MyProgressView(string Progress);

/// <summary>My progress: quiet, on track or completed; none for someone who hasn't committed.</summary>
public static class MyProgress
{
    public static MyProgressView Project(IReadOnlyList<object> history, string? personId, string today)
    {
        var (committed, completed, onTrackOn) = (false, false, (string?)null);
        foreach (var e in history)
            switch (e)
            {
                case Committed c when c.PersonId == personId: (committed, completed, onTrackOn) = (true, false, null); break;
                case CommitmentDropped d when d.PersonId == personId: committed = false; break;
                case MarkedOnTrack t when t.PersonId == personId: onTrackOn = t.On; break;
                case MarkedCompleted m when m.PersonId == personId: completed = true; break;
            }
        return new(!committed ? "none" : completed ? "completed" : StillCounts(onTrackOn, today) ? "on track" : "quiet");
    }

    /// <summary>On track counts for 7 days, the day itself included. After that they are quiet, never behind.</summary>
    private static bool StillCounts(string? on, string today) =>
        on is not null && DateOnly.ParseExact(on, "yyyy-MM-dd").AddDays(7) > DateOnly.ParseExact(today, "yyyy-MM-dd");

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/my-progress", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        var person = http.Headers[Ids.PersonIdHeader].ToString();
        return Results.Ok(Project(history, Ids.IsValidId(person) ? person : null, Ids.Today()));
    }
}
