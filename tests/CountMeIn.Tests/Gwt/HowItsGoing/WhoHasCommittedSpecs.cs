using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class WhoHasCommittedSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void Ann_is_on_track_someone_is_quiet() =>
        Chapter.Scenario("Ann is on track, someone is quiet")
            .Given(Commits("p1"), Named("p1", "Ann"), Commits("p2"), OnTrack("p1"))
            .ThenView("Who has committed", h => WhoHasCommitted.Project(h, Jan10), new WhoHasCommittedView(true, [new("Ann", "on track"), new("Someone", "quiet")]));

    [Fact]
    public void An_interest_check_has_nobody_committed() =>
        Chapter.Scenario("An interest check has nobody committed")
            .Given(Eve, Interested("p1", "Ann"))
            .ThenView("Who has committed", h => WhoHasCommitted.Project(h, Jan10), new WhoHasCommittedView(false, []));

    [Fact]
    public void The_name_from_before_it_became_a_commitment() =>
        Chapter.Scenario("The name from before it became a commitment")
            .Given(Eve, Interested("p1", "Ann"), Turned(), Commits("p1"), Completes("p1", Jan10))
            .ThenView("Who has committed", h => WhoHasCommitted.Project(h, Jan10), new WhoHasCommittedView(true, [new("Ann", "completed")]));
}
