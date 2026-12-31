using CountMeIn.Domain;
using CountMeIn.Features.ShowInterest;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Ev;

namespace CountMeIn.Tests.Specs;

public class MyPlaceSpecs
{
    static readonly HistoryChapter Chapter = new("Pitch page, one view per part");

    [Fact]
    public void Not_in_yet_you_can_count_yourself_in() =>
        Chapter.Scenario("Not in yet: you can count yourself in")
            .Given(Started())
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("can-join", null));

    [Fact]
    public void Youre_in_by_the_name_you_gave() =>
        Chapter.Scenario("You're in, by the name you gave")
            .Given(Started(), In("c1", "p1", "Ana"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("in", "Ana"));

    [Fact]
    public void Someone_else_being_in_doesnt_make_you_in() =>
        Chapter.Scenario("Someone else being in doesn't make you in")
            .Given(Started(), In("c1", "p2", "Ben"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("can-join", null));

    [Fact]
    public void You_took_yourself_off() =>
        Chapter.Scenario("You took yourself off")
            .Given(Started(), In("c1", "p1", "Ana"), Out("c1", "p1"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("can-join", null));

    [Fact]
    public void Closed_nothing_to_do() =>
        Chapter.Scenario("Closed: nothing to do")
            .Given(Started(), In("c1", "p1", "Ana"), Closed())
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("closed", null));

    [Fact]
    public void In_with_one_tap_no_name_yet() =>
        Chapter.Scenario("In with one tap, no name yet")
            .Given(Started(), Tapped("c1", "p1"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("in", null));

    [Fact]
    public void In_by_the_name_you_added() =>
        Chapter.Scenario("You're in, by the name you added")
            .Given(Started(), Tapped("c1", "p1"), Named("c1", "p1", "Ann"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("in", "Ann"));

    [Fact]
    public void Left_and_tapped_again_the_old_name_is_gone() =>
        Chapter.Scenario("Left and tapped again: the old name is gone")
            .Given(Started(), Tapped("c1", "p1"), Named("c1", "p1", "Ann"), Out("c1", "p1"), Tapped("c1", "p1"))
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("in", null));

    [Fact]
    public void A_commitment_is_not_an_interest_check() =>
        Chapter.Scenario("A commitment is not an interest check")
            .Given(Commitments.Run)
            .ThenView("My Place", h => MyPlace.Project(h, "p1", Today), new MyPlaceView("commitment", null));
}
