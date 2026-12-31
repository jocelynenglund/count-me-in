using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class ProgressTogetherSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void One_on_track_one_completed_one_quiet() =>
        Chapter.Scenario("One on track, one completed, one quiet")
            .Given(Commits("p1"), Commits("p2"), Commits("p3"), OnTrack("p1"), Completes("p2", "2027-01-09"))
            .ThenView("Progress together", h => ProgressTogether.Project(h, Jan10), new ProgressTogetherView(1, 1));

    [Fact]
    public void Who_drops_it_no_longer_counts() =>
        Chapter.Scenario("Who drops it no longer counts")
            .Given(Commits("p1"), OnTrack("p1"), Drops("p1"))
            .ThenView("Progress together", h => ProgressTogether.Project(h, Jan10), new ProgressTogetherView(0, 0));
}
