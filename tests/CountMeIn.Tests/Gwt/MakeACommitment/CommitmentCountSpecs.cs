using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class CommitmentCountSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void Two_committed_one_dropped_out() =>
        Chapter.Scenario("Two committed, one dropped out")
            .Given(Run, Commits("p1", "run"), Commits("p2", "run"), Commits("p3", "run"), Drops("p3", "run"))
            .ThenView("Commitment count", h => CommitmentCount.Project(h), new CommitmentCountView(2, 0, 10, 10, 2));

    [Fact]
    public void It_was_an_interest_check_one_has_committed_so_far() =>
        Chapter.Scenario("It was an interest check, one has committed so far")
            .Given(Eve, Interested("p1"), Interested("p2"), Interested("p3"), Turned(), Commits("p1"))
            .ThenView("Commitment count", h => CommitmentCount.Project(h), new CommitmentCountView(1, 2, 27, 10, 1));

    [Fact]
    public void Dropping_out_is_not_going_back_to_interested() =>
        Chapter.Scenario("Dropping out is not going back to interested")
            .Given(Eve, Interested("p1"), Turned(), Commits("p1"), Drops("p1"))
            .ThenView("Commitment count", h => CommitmentCount.Project(h), new CommitmentCountView(0, 0, 27, 10, 0));
}
