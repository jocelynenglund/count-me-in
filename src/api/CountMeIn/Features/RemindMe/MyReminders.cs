using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.RemindMe;

public sealed record MyRemindersView(string Status, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? HowOften = null, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Day = null, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Time = null);

/// <summary>My reminders: on (with what they chose last), off (can choose), or none (not committed, or completed).</summary>
public static class MyReminders
{
    public static MyRemindersView Project(IReadOnlyList<object> history, string? personId)
    {
        RemindersChosen? chosen = null; var can = false;
        foreach (var e in history)
            switch (e)
            {
                case Committed c when c.PersonId == personId: can = true; break;
                case CommitmentDropped d when d.PersonId == personId: (can, chosen) = (false, null); break;
                case MarkedCompleted m when m.PersonId == personId: (can, chosen) = (false, null); break;
                case RemindersChosen r when r.PersonId == personId: chosen = r; break;
                case RemindersStopped s when s.PersonId == personId: chosen = null; break;
            }
        return chosen is not null ? new("on", chosen.HowOften, chosen.Day, chosen.Time) : new(can ? "off" : "none");
    }

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/my-reminders", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        var person = http.Headers[Ids.PersonIdHeader].ToString();
        return Results.Ok(Project(history, Ids.IsValidId(person) ? person : null));
    }
}
