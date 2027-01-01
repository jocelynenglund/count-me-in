using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class MarkCompletedSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void I_did_it() =>
        Chapter.Scenario("I did it")
            .Given(Commits("p1"))
            .When("Mark completed", new MarkCompleted("eve", "p1", "2027-03-01"), MarkCompletedSlice.Decide)
            .Then(Completes("p1"));

    [Fact]
    public void Havent_committed() =>
        Chapter.Scenario("Haven't committed")
            .Given(Interested("p1"))
            .When("Mark completed", new MarkCompleted("eve", "p1", "2027-03-01"), MarkCompletedSlice.Decide)
            .ThenNothing("You haven't committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Completed_twice() =>
        Chapter.Scenario("Completed twice")
            .Given(Commits("p1"), Completes("p1"))
            .When("Mark completed", new MarkCompleted("eve", "p1", "2027-03-02"), MarkCompletedSlice.Decide)
            .ThenNothing("You've already completed it", nameof(ErrorKind.Conflict));

    [Fact]
    public void Completing_something_that_isnt_there() =>
        Chapter.Scenario("Completing something that isn't there")
            .Given()
            .When("Mark completed", new MarkCompleted("nope", "p1", "2027-03-01"), MarkCompletedSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
