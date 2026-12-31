using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class CommitmentMeterSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void One_of_each() =>
        Chapter.Scenario("One of each")
            .Given(Eve, Turned(), Commits("p1"), Commits("p2"), Commits("p3"), OnTrack("p1"), Completes("p2", "2027-01-09"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-10"), new CommitmentMeterView(27, 3, 1, 1, 0));

    [Fact]
    public void On_track_first_then_completed_only_green() =>
        Chapter.Scenario("On track first, then completed: only green")
            .Given(Eve, Turned(), Commits("p1"), OnTrack("p1"), Completes("p1", "2027-01-12"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-12"), new CommitmentMeterView(27, 1, 0, 1, 0));

    [Fact]
    public void A_week_later_back_to_blue() =>
        Chapter.Scenario("A week later: back to blue")
            .Given(Eve, Turned(), Commits("p1"), OnTrack("p1"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-17"), new CommitmentMeterView(27, 1, 0, 0, 0));

    [Fact]
    public void More_people_than_the_goal() =>
        Chapter.Scenario("More people than the goal")
            .Given(Eve with { Goal = 2 }, Turned(), Commits("p1"), Commits("p2"), Commits("p3"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-10"), new CommitmentMeterView(2, 3, 0, 0, 0));

    [Fact]
    public void Who_drops_it_leaves_the_bar() =>
        Chapter.Scenario("Who drops it leaves the bar")
            .Given(Eve, Interested("p1"), Turned(), Commits("p1"), Completes("p1", "2027-01-09"), Drops("p1"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-10"), new CommitmentMeterView(27, 0, 0, 0, 0));

    [Fact]
    public void It_was_an_interest_check_one_has_committed_so_far() =>
        Chapter.Scenario("It was an interest check, one has committed so far")
            .Given(Eve, Interested("p1"), Interested("p2"), Interested("p3"), Turned(), Commits("p1"))
            .ThenView("Commitment meter", h => CommitmentMeter.Project(h, "2027-01-10"), new CommitmentMeterView(27, 1, 0, 0, 2));
}
