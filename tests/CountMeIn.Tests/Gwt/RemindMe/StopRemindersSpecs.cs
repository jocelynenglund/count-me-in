using CountMeIn.Domain;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class StopRemindersSpecs
{
    static readonly HistoryChapter Chapter = new("Remind me");

    [Fact]
    public void No_more_reminders() =>
        Chapter.Scenario("No more reminders")
            .Given(Daily())
            .When("Stop reminders", new StopReminders("eve", "p1"), StopRemindersSlice.Decide)
            .Then(Stops);

    [Fact]
    public void There_were_none() =>
        Chapter.Scenario("There were none")
            .Given()
            .When("Stop reminders", new StopReminders("eve", "p1"), StopRemindersSlice.Decide)
            .ThenNothing();
}
