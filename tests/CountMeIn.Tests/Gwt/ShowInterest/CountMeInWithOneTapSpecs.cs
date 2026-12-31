using CountMeIn.Domain;
using CountMeIn.Features.ShowInterest;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Ev;

namespace CountMeIn.Tests.Specs;

public class CountMeInWithOneTapSpecs
{
    static readonly HistoryChapter Chapter = new("Show interest");

    [Fact]
    public void One_tap_and_youre_in() =>
        Chapter.Scenario("One tap and you're in")
            .Given(Started())
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .Then(Tapped("c1", "p1"));

    [Fact]
    public void It_closed_while_the_page_was_open() =>
        Chapter.Scenario("It closed while the page was open")
            .Given(Started(), Closed())
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .ThenNothing("This interest check has closed", nameof(ErrorKind.Conflict));

    [Fact]
    public void Tapping_twice_counts_once() =>
        Chapter.Scenario("Tapping twice counts once")
            .Given(Started(), Tapped("c1", "p1"))
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .ThenNothing("You're already counted in", nameof(ErrorKind.Conflict));

    [Fact]
    public void Left_then_tapped_again() =>
        Chapter.Scenario("Left, then tapped again")
            .Given(Started(), In("c1", "p1", "Ana"), Out("c1", "p1"))
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .Then(Tapped("c1", "p1"));

    [Fact]
    public void One_tap_needs_a_valid_person_id() =>
        Chapter.Scenario("One tap needs a valid person id")
            .Given(Started())
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "a b", Today), CountMeInWithOneTapSlice.Decide)
            .ThenNothing("invalid personId", nameof(ErrorKind.Invalid));

    [Fact]
    public void One_tap_on_no_such_check() =>
        Chapter.Scenario("One tap on no such check")
            .Given()
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));

    [Fact]
    public void It_became_a_commitment_while_the_page_was_open() =>
        Chapter.Scenario("It became a commitment while the page was open")
            .Given(Started(), new TurnedIntoACommitment("c1", Today))
            .When("Count Me In With One Tap", new CountMeInWithOneTap("c1", "p1", Today), CountMeInWithOneTapSlice.Decide)
            .ThenNothing("This is a commitment now. Open the page again to commit.", nameof(ErrorKind.Conflict));
}
