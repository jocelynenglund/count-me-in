using CountMeIn.Domain;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class ChooseRemindersSpecs
{
    static readonly HistoryChapter Chapter = new("Remind me");

    [Fact]
    public void Every_Sunday_at_19_00() =>
        Chapter.Scenario("Every Sunday at 19:00")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", "Sunday", "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .Then(Sundays());

    [Fact]
    public void Havent_committed() =>
        Chapter.Scenario("Haven't committed")
            .Given(Interested("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", "Sunday", "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("You haven't committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Every_day_needs_no_weekday() =>
        Chapter.Scenario("Every day needs no weekday")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every day", "Sunday", "08:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .Then(Daily());

    [Fact]
    public void Every_week_needs_a_weekday() =>
        Chapter.Scenario("Every week needs a weekday")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", null, "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("Which day of the week?", nameof(ErrorKind.Invalid));

    [Fact]
    public void How_often_is_one_of_two() =>
        Chapter.Scenario("How often is one of two")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every hour", "Sunday", "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("How often? Every day or every week.", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_time_that_is_not_a_time() =>
        Chapter.Scenario("A time that is not a time")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", "Sunday", "25:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("What time? Like 19:00.", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_time_zone_nobody_lives_in() =>
        Chapter.Scenario("A time zone nobody lives in")
            .Given(Commits("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", "Sunday", "19:00", "Mars/Base"), ChooseRemindersSlice.Decide)
            .ThenNothing("Couldn't tell which time zone you're in", nameof(ErrorKind.Invalid));

    [Fact]
    public void Nothing_left_to_be_reminded_of() =>
        Chapter.Scenario("Nothing left to be reminded of")
            .Given(Commits("p1"), Completes("p1"))
            .When("Choose reminders", new ChooseReminders("eve", "p1", "every week", "Sunday", "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("You've already completed it", nameof(ErrorKind.Conflict));

    [Fact]
    public void Reminders_for_something_that_isnt_there() =>
        Chapter.Scenario("Reminders for something that isn't there")
            .Given()
            .When("Choose reminders", new ChooseReminders("nope", "p1", "every week", "Sunday", "19:00", "Europe/Stockholm"), ChooseRemindersSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
