using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class MyProgressSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void Said_nothing_yet() =>
        Chapter.Scenario("Said nothing yet")
            .Given(Commits("p1"))
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-01-10"), new MyProgressView("quiet"));

    [Fact]
    public void On_track_this_week() =>
        Chapter.Scenario("On track this week")
            .Given(Commits("p1"), OnTrack("p1"))
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-01-16"), new MyProgressView("on track"));

    [Fact]
    public void A_week_later_quiet_not_behind() =>
        Chapter.Scenario("A week later: quiet, not behind")
            .Given(Commits("p1"), OnTrack("p1"))
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-01-17"), new MyProgressView("quiet"));

    [Fact]
    public void Completed() =>
        Chapter.Scenario("Completed")
            .Given(Commits("p1"), Completes("p1"))
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-06-01"), new MyProgressView("completed"));

    [Fact]
    public void Hasnt_committed_nothing_to_say() =>
        Chapter.Scenario("Hasn't committed: nothing to say")
            .Given(Run)
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-01-10"), new MyProgressView("none"));

    [Fact]
    public void Dropped_it_and_committed_again_a_fresh_start() =>
        Chapter.Scenario("Dropped it and committed again: a fresh start")
            .Given(Commits("p1"), Completes("p1"), Drops("p1"), Commits("p1"))
            .ThenView("My progress", h => MyProgress.Project(h, "p1", "2027-06-01"), new MyProgressView("quiet"));
}
