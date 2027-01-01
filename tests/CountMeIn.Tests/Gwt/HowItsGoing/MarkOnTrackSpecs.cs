using CountMeIn.Domain;
using CountMeIn.Features.HowItsGoing;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class MarkOnTrackSpecs
{
    static readonly HistoryChapter Chapter = new("How it's going");

    [Fact]
    public void Still_on_track() =>
        Chapter.Scenario("Still on track")
            .Given(Commits("p1"))
            .When("Mark on track", new MarkOnTrack("eve", "p1", "2027-01-10"), MarkOnTrackSlice.Decide)
            .Then(OnTrack("p1"));

    [Fact]
    public void Havent_committed() =>
        Chapter.Scenario("Haven't committed")
            .Given(Interested("p1"))
            .When("Mark on track", new MarkOnTrack("eve", "p1", "2027-01-10"), MarkOnTrackSlice.Decide)
            .ThenNothing("You haven't committed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Already_completed() =>
        Chapter.Scenario("Already completed")
            .Given(Commits("p1"), Completes("p1"))
            .When("Mark on track", new MarkOnTrack("eve", "p1", "2027-03-08"), MarkOnTrackSlice.Decide)
            .ThenNothing("You've already completed it", nameof(ErrorKind.Conflict));

    [Fact]
    public void Twice_the_same_day() =>
        Chapter.Scenario("Twice the same day")
            .Given(Commits("p1"), OnTrack("p1"))
            .When("Mark on track", new MarkOnTrack("eve", "p1", "2027-01-10"), MarkOnTrackSlice.Decide)
            .ThenNothing();

    [Fact]
    public void On_track_again_the_week_after() =>
        Chapter.Scenario("On track again the week after")
            .Given(Commits("p1"), OnTrack("p1"))
            .When("Mark on track", new MarkOnTrack("eve", "p1", "2027-01-17"), MarkOnTrackSlice.Decide)
            .Then(OnTrack("p1", "2027-01-17"));

    [Fact]
    public void On_track_with_something_that_isnt_there() =>
        Chapter.Scenario("On track with something that isn't there")
            .Given()
            .When("Mark on track", new MarkOnTrack("nope", "p1", Jan10), MarkOnTrackSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
