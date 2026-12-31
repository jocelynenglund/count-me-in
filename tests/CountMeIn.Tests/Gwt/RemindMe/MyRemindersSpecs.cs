using CountMeIn.Domain;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class MyRemindersSpecs
{
    static readonly HistoryChapter Chapter = new("Remind me");

    [Fact]
    public void What_I_chose_last() =>
        Chapter.Scenario("What I chose last")
            .Given(Daily(), Sundays())
            .ThenView("My reminders", h => MyReminders.Project(h, "p1"), new MyRemindersView("on", "every week", "Sunday", "19:00"));

    [Fact]
    public void Committed_no_reminders() =>
        Chapter.Scenario("Committed, no reminders")
            .Given(Commits("p1"))
            .ThenView("My reminders", h => MyReminders.Project(h, "p1"), new MyRemindersView("off"));

    [Fact]
    public void Stopped_them() =>
        Chapter.Scenario("Stopped them")
            .Given(Commits("p1"), Daily(), Stops)
            .ThenView("My reminders", h => MyReminders.Project(h, "p1"), new MyRemindersView("off"));

    [Fact]
    public void Completed_none_to_choose() =>
        Chapter.Scenario("Completed: none to choose")
            .Given(Commits("p1"), Daily(), Completes("p1"))
            .ThenView("My reminders", h => MyReminders.Project(h, "p1"), new MyRemindersView("none"));
}
