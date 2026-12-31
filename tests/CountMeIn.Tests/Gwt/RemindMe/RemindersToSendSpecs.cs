using CountMeIn.Domain;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class RemindersToSendSpecs
{
    static readonly HistoryChapter Chapter = new("Remind me");

    [Fact]
    public void Its_Sunday_19_00() =>
        Chapter.Scenario("It's Sunday 19:00")
            .Given(Sundays())
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:00")), new ReminderToSend[] { new("eve", "p1", "2027-01-03") });

    [Fact]
    public void One_minute_too_early() =>
        Chapter.Scenario("One minute too early")
            .Given(Sundays())
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T18:59")), Array.Empty<ReminderToSend>());

    [Fact]
    public void More_than_an_hour_late() =>
        Chapter.Scenario("More than an hour late")
            .Given(Sundays())
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T20:01")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Already_sent_today() =>
        Chapter.Scenario("Already sent today")
            .Given(Sundays(), WasSent("2027-01-03"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:01")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Stopped() =>
        Chapter.Scenario("Stopped")
            .Given(Sundays(), Stops)
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:00")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Not_any_more() =>
        Chapter.Scenario("Not any more")
            .Given(Sundays(), Drops("p1"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:00")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Already_completed() =>
        Chapter.Scenario("Already completed")
            .Given(Sundays(), Completes("p1", "2027-01-02"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:00")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Not_on_a_Monday() =>
        Chapter.Scenario("Not on a Monday")
            .Given(Sundays())
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-04T19:00")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Every_day_the_day_after_one_was_sent() =>
        Chapter.Scenario("Every day, the day after one was sent")
            .Given(Daily(), WasSent("2027-01-03"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-04T08:00")), new ReminderToSend[] { new("eve", "p1", "2027-01-04") });

    [Fact]
    public void Late_in_the_evening_looked_at_after_midnight() =>
        Chapter.Scenario("Late in the evening, looked at after midnight")
            .Given(Daily("23:30"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-04T00:10")), new ReminderToSend[] { new("eve", "p1", "2027-01-03") });

    [Fact]
    public void Chosen_just_after_the_time_the_first_one_is_next_time() =>
        Chapter.Scenario("Chosen just after the time: the first one is next time")
            .Given(Sundays(at: "2027-01-03T18:30:00Z"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, Stockholm("2027-01-03T19:31")), Array.Empty<ReminderToSend>());

    [Fact]
    public void Summer_time_19_00_is_still_19_00_there() =>
        Chapter.Scenario("Summer time: 19:00 is still 19:00 there")
            .Given(Sundays())
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, DateTimeOffset.Parse("2027-07-04T19:00+02:00")), new ReminderToSend[] { new("eve", "p1", "2027-07-04") });

    [Fact]
    public void The_hour_the_clocks_skip_in_spring() =>
        Chapter.Scenario("The hour the clocks skip in spring")
            .Given(Daily("02:30"))
            .ThenView("Reminders to send", h => RemindersToSend.Project(h, DateTimeOffset.Parse("2027-03-28T03:30+02:00")), new ReminderToSend[] { new("eve", "p1", "2027-03-28") });
}
