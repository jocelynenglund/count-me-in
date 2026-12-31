using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class MyCommitmentSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void New_here() =>
        Chapter.Scenario("New here")
            .Given(Run)
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("open", null));

    [Fact]
    public void I_counted_in_before_it_became_a_commitment() =>
        Chapter.Scenario("I counted in before it became a commitment")
            .Given(Interested("p1"), Turned())
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("interested", null));

    [Fact]
    public void I_committed() =>
        Chapter.Scenario("I committed")
            .Given(Commits("p1", "run"))
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("committed", null));

    [Fact]
    public void The_name_I_gave_stays_when_I_commit() =>
        Chapter.Scenario("The name I gave stays when I commit")
            .Given(Eve, Interested("p1", "Ann"), Turned(), Commits("p1"))
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("committed", "Ann"));

    [Fact]
    public void Dropped_it_open_and_the_name_is_gone() =>
        Chapter.Scenario("Dropped it: open, and the name is gone")
            .Given(Eve, Interested("p1", "Ann"), Turned(), Commits("p1"), Drops("p1"))
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("open", null));

    [Fact]
    public void Closed_for_new_people() =>
        Chapter.Scenario("Closed for new people")
            .Given(Run, ClosedOf("run"))
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("closed", null));

    [Fact]
    public void Closed_but_I_had_committed() =>
        Chapter.Scenario("Closed, but I had committed")
            .Given(Run, Commits("p1", "run"), ClosedOf("run"))
            .ThenView("My commitment", h => MyCommitment.Project(h, "p1", Jan10), new MyCommitmentView("committed", null));
}
