using CountMeIn.Domain;
using CountMeIn.Features.ShowInterest;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Ev;

namespace CountMeIn.Tests.Specs;

public class AddMyNameSpecs
{
    static readonly HistoryChapter Chapter = new("Show interest");

    [Fact]
    public void Ann_adds_her_name() =>
        Chapter.Scenario("Ann adds her name")
            .Given(Started(), Tapped("c1", "p1"))
            .When("Add My Name", new AddMyName("c1", "p1", " Ann "), AddMyNameSlice.Decide)
            .Then(Named("c1", "p1", "Ann"));

    [Fact]
    public void Saved_with_the_box_empty() =>
        Chapter.Scenario("Saved with the box empty")
            .Given(Started(), Tapped("c1", "p1"))
            .When("Add My Name", new AddMyName("c1", "p1", " "), AddMyNameSlice.Decide)
            .ThenNothing("What's your name?", nameof(ErrorKind.Invalid));

    [Fact]
    public void Not_counted_in() =>
        Chapter.Scenario("Not counted in")
            .Given(Started())
            .When("Add My Name", new AddMyName("c1", "p1", "Ann"), AddMyNameSlice.Decide)
            .ThenNothing("You're not counted in", nameof(ErrorKind.Conflict));

    [Fact]
    public void Left_before_adding_a_name() =>
        Chapter.Scenario("Left before adding a name")
            .Given(Started(), Tapped("c1", "p1"), Out("c1", "p1"))
            .When("Add My Name", new AddMyName("c1", "p1", "Ann"), AddMyNameSlice.Decide)
            .ThenNothing("You're not counted in", nameof(ErrorKind.Conflict));

    [Fact]
    public void An_added_name_cant_be_longer_than_60_characters() =>
        Chapter.Scenario("An added name can't be longer than 60 characters")
            .Given(Started(), Tapped("c1", "p1"))
            .When("Add My Name", new AddMyName("c1", "p1", new string('n', 61)), AddMyNameSlice.Decide)
            .ThenNothing("Your name must be 60 characters or fewer", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_name_on_no_such_check() =>
        Chapter.Scenario("A name on no such check")
            .Given()
            .When("Add My Name", new AddMyName("c1", "p1", "Ann"), AddMyNameSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));

    [Fact]
    public void Who_commits_can_add_a_name_too() =>
        Chapter.Scenario("Who commits can add a name too")
            .Given(Commitments.Run, Commitments.Commits("p1", "run"))
            .When("Add My Name", new AddMyName("run", "p1", "Ann"), AddMyNameSlice.Decide)
            .Then(new NameAdded("run", "p1", Ids.PersonHandle("run", "p1"), "Ann"));
}
