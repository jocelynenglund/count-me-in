using System.Globalization;
using System.Text.Json;
using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.RemindMe;

/// <summary>Remind me every day, or every week on a day. Browser notifications only. Choosing again replaces the last choice. At is now, in UTC.</summary>
public sealed record ChooseReminders(string CheckId, string? PersonId, string? HowOften, string? Day, string? Time, string? TimeZone, string? At = null);

public static class ChooseRemindersSlice
{
    private static readonly string[] Days = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    public static Decision Decide(IReadOnlyList<object> history, ChooseReminders cmd)
    {
        if (history.Count == 0) return Decision.NotFound("No such interest check");
        var me = WhereTheyAre(history, cmd.PersonId);
        if (!me.Committed) return Decision.Conflict("You haven't committed");
        if (me.Completed) return Decision.Conflict("You've already completed it");
        if (cmd.HowOften is not ("every day" or "every week")) return Decision.Invalid("How often? Every day or every week.");
        if (cmd.HowOften == "every week" && !Days.Contains(cmd.Day)) return Decision.Invalid("Which day of the week?");
        if (!TimeOnly.TryParseExact(cmd.Time, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)) return Decision.Invalid("What time? Like 19:00.");
        if (string.IsNullOrEmpty(cmd.TimeZone) || cmd.TimeZone.Length > 64 || !TimeZoneInfo.TryFindSystemTimeZoneById(cmd.TimeZone, out _))
            return Decision.Invalid("Couldn't tell which time zone you're in");

        return Decision.Accept(new RemindersChosen(cmd.CheckId, cmd.PersonId!, cmd.HowOften, cmd.HowOften == "every week" ? cmd.Day : null, cmd.Time!, cmd.TimeZone, cmd.At));
    }

    /// <summary>The fold this rule needs: has the person committed, and have they completed it.</summary>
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

public record ChooseRemindersRequest(string? PersonId, string? HowOften, string? Day, string? Time, string? TimeZone, JsonElement? Subscription);

public static class ChooseRemindersEndpoint
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapPost("/checks/{checkId}/reminders", Handle);
        // What the browser needs to subscribe: the public half of the module's notification key.
        group.MapGet("/push-key", (VapidKeys keys) => Results.Ok(new { publicKey = keys.PublicKey }));
    }

    private static async Task<IResult> Handle(string checkId, ChooseRemindersRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store, ReminderAddresses addresses)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        // The address stays out of the events. Only the browsers' own notification services are accepted.
        if (PushAddress.Parse(req.Subscription) is not { } address) return Results.BadRequest(new { error = "This browser didn't give an address for notifications" });

        var cmd = new ChooseReminders(checkId, req.PersonId, req.HowOften, req.Day, req.Time, req.TimeZone, DateTimeOffset.UtcNow.ToString("O"));
        var d = await CheckStore.Execute(store, checkId, history => ChooseRemindersSlice.Decide(history, cmd));
        if (d.Accepted) addresses.Remember(checkId, req.PersonId!, address);
        return d.ToResult();
    }
}
