using CountMeIn.Domain;

namespace CountMeIn.Tests.Specs;

/// <summary>Plain events for the commitment specs, as the plan on the board gives them.</summary>
static class Commitments
{
    public const string Jan10 = "2027-01-10";
    static string H(string c, string p) => Ids.PersonHandle(c, p);

    public static CommitmentStarted Run => new("run", "Run 5 km before summer", "", 10, null, Ids.Sha256Hex("k1"));
    public static InterestCheckStarted Eve => new("eve", "Learn the EVE Stack in 2027", "", 27, null, Ids.Sha256Hex("k1"));
    public static InterestCheckStarted Bbq => new("bbq", "Barbecue on Saturday", "", 8, null, Ids.Sha256Hex("k1"));
    public static InterestCheckClosed ClosedOf(string c) => new(c, Jan10);
    public static InterestShown Interested(string p, string? name = null) => new("eve", p, H("eve", p), name, null, "2026-12-31");
    public static TurnedIntoACommitment Turned(string c = "eve") => new(c, Jan10);
    public static Committed Commits(string p, string c = "eve") => new(c, p, H(c, p), Jan10);
    public static CommitmentDropped Drops(string p, string c = "eve") => new(c, p, H(c, p), Jan10);
    public static MarkedOnTrack OnTrack(string p, string on = Jan10) => new("eve", p, H("eve", p), on);
    public static MarkedCompleted Completes(string p, string on = "2027-03-01") => new("eve", p, H("eve", p), on);
    public static NameAdded Named(string p, string name) => new("eve", p, H("eve", p), name);
    public static RemindersChosen Sundays(string? at = null) => new("eve", "p1", "every week", "Sunday", "19:00", "Europe/Stockholm", at);
    public static RemindersChosen Daily(string time = "08:00") => new("eve", "p1", "every day", null, time, "Europe/Stockholm");
    public static RemindersStopped Stops => new("eve", "p1");
    public static ReminderSent WasSent(string date) => new("eve", "p1", date);
    /// <summary>A winter time in Stockholm.</summary>
    public static DateTimeOffset Stockholm(string local) => DateTimeOffset.Parse(local + "+01:00", System.Globalization.CultureInfo.InvariantCulture);
}
