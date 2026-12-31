using CountMeIn.Domain;
using CountMeIn.Features.RemindMe;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class SendReminderSpecs
{
    static readonly HistoryChapter Chapter = new("Remind me");

    [Fact]
    public void Sent() =>
        Chapter.Scenario("Sent")
            .Given(Sundays())
            .When("Send reminder", new SendReminder("eve", "p1", "2027-01-03"), SendReminderSlice.Decide)
            .Then(WasSent("2027-01-03"));

    [Fact]
    public void Never_twice_the_same_day() =>
        Chapter.Scenario("Never twice the same day")
            .Given(Sundays(), WasSent("2027-01-03"))
            .When("Send reminder", new SendReminder("eve", "p1", "2027-01-03"), SendReminderSlice.Decide)
            .ThenNothing();
}
