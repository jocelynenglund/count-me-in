using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class CommitSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void I_commit() =>
        Chapter.Scenario("I commit")
            .Given(Run)
            .When("Commit", new Commit("run", "p1", Jan10), CommitSlice.Decide)
            .Then(Commits("p1", "run"));

    [Fact]
    public void Tapping_twice_counts_once() =>
        Chapter.Scenario("Tapping twice counts once")
            .Given(Run, Commits("p1", "run"))
            .When("Commit", new Commit("run", "p1", Jan10), CommitSlice.Decide)
            .ThenNothing("You've already committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void This_one_only_asks_whos_interested() =>
        Chapter.Scenario("This one only asks who's interested")
            .Given(Bbq)
            .When("Commit", new Commit("bbq", "p1", Jan10), CommitSlice.Decide)
            .ThenNothing("This one only asks who's interested", nameof(ErrorKind.Conflict));

    [Fact]
    public void Interested_before_commits_now() =>
        Chapter.Scenario("Interested before, commits now")
            .Given(Eve, Interested("p1"), Turned())
            .When("Commit", new Commit("eve", "p1", Jan10), CommitSlice.Decide)
            .Then(Commits("p1"));

    [Fact]
    public void Dropped_it_then_back() =>
        Chapter.Scenario("Dropped it, then back")
            .Given(Run, Commits("p1", "run"), Drops("p1", "run"))
            .When("Commit", new Commit("run", "p1", Jan10), CommitSlice.Decide)
            .Then(Commits("p1", "run"));

    [Fact]
    public void The_commitment_has_closed() =>
        Chapter.Scenario("The commitment has closed")
            .Given(Run, ClosedOf("run"))
            .When("Commit", new Commit("run", "p1", Jan10), CommitSlice.Decide)
            .ThenNothing("This commitment has closed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Committing_needs_a_valid_person_id() =>
        Chapter.Scenario("Committing needs a valid person id")
            .Given(Run)
            .When("Commit", new Commit("run", "a b", Jan10), CommitSlice.Decide)
            .ThenNothing("invalid personId", nameof(ErrorKind.Invalid));

    [Fact]
    public void Committing_to_nothing() =>
        Chapter.Scenario("Committing to nothing")
            .Given()
            .When("Commit", new Commit("run", "p1", Jan10), CommitSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
