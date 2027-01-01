using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class DropMyCommitmentSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void Not_any_more() =>
        Chapter.Scenario("Not any more")
            .Given(Commits("p1", "run"))
            .When("Drop my commitment", new DropMyCommitment("run", "p1", Jan10), DropMyCommitmentSlice.Decide)
            .Then(Drops("p1", "run"));

    [Fact]
    public void Never_committed() =>
        Chapter.Scenario("Never committed")
            .Given(Run)
            .When("Drop my commitment", new DropMyCommitment("run", "p1", Jan10), DropMyCommitmentSlice.Decide)
            .ThenNothing("You haven't committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Dropping_twice() =>
        Chapter.Scenario("Dropping twice")
            .Given(Run, Commits("p1", "run"), Drops("p1", "run"))
            .When("Drop my commitment", new DropMyCommitment("run", "p1", Jan10), DropMyCommitmentSlice.Decide)
            .ThenNothing("You haven't committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Dropping_out_of_nothing() =>
        Chapter.Scenario("Dropping out of nothing")
            .Given()
            .When("Drop my commitment", new DropMyCommitment("nope", "p1", Jan10), DropMyCommitmentSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
