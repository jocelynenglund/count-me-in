using System.Globalization;
using CountMeIn.Domain;

namespace CountMeIn.Features.RemindMe;

public sealed record ReminderToSend(string CheckId, string PersonId, string Date);

/// <summary>Reminders to send: the to-do list for the clock. Date is the day where the person lives. More than an hour late is
/// skipped, so nobody gets an old reminder after a restart.</summary>
public static class RemindersToSend
{
    private static readonly TimeSpan TooLate = TimeSpan.FromHours(1);

    public static IReadOnlyList<ReminderToSend> Project(IReadOnlyList<object> history, DateTimeOffset now)
    {
        var chosen = new Dictionary<string, RemindersChosen>();
        var sent = new HashSet<(string, string)>();
        foreach (var e in history)
            switch (e)
            {
                case RemindersChosen r: chosen[r.PersonId] = r; break;
                case RemindersStopped s: chosen.Remove(s.PersonId); break;
                case CommitmentDropped d: chosen.Remove(d.PersonId); break;
                case MarkedCompleted m: chosen.Remove(m.PersonId); break;
                case ReminderSent s: sent.Add((s.PersonId, s.Date)); break;
            }
        return chosen.Values.Select(r => (r, date: DueDate(r, now)))
            .Where(x => x.date is not null && !sent.Contains((x.r.PersonId, x.date)))
            .Select(x => new ReminderToSend(x.r.CheckId, x.r.PersonId, x.date!)).ToList();
    }

    /// <summary>The day a reminder is due for right now, or null. Yesterday counts too: 23:30 is still due at 00:10.</summary>
    private static string? DueDate(RemindersChosen r, DateTimeOffset now)
    {
        if (!TimeZoneInfo.TryFindSystemTimeZoneById(r.TimeZone, out var zone)) return null;
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now, zone).DateTime);
        var time = TimeOnly.ParseExact(r.Time, "HH:mm", CultureInfo.InvariantCulture);
        foreach (var day in new[] { today, today.AddDays(-1) })
        {
            if (r.HowOften == "every week" && day.DayOfWeek.ToString() != r.Day) continue;
            var local = day.ToDateTime(time);
            if (zone.IsInvalidTime(local)) local = local.AddHours(1); // the hour the clocks skip in spring
            var due = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, zone));
            if (due > now || now - due > TooLate) continue;
            // Chosen at 19:30 for 19:00: the first one is next time, not right away.
            if (r.At is not null && DateTimeOffset.Parse(r.At, CultureInfo.InvariantCulture) > due) continue;
            return day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
        return null;
    }
}
