using CountMeIn.Domain;
using CountMeIn.Features.PickALook;

namespace CountMeIn.Tests.Specs;

/// <summary>Choose Theme: the plan's four scenarios (slice S9).</summary>
public class ChooseThemeSpecs
{
    static readonly HistoryChapter Chapter = new("Pick a look");

    static ChooseTheme Pick(string theme, string checkId = "c1", string ownerKey = "k1") => new(checkId, ownerKey, theme);

    [Fact]
    public void The_owner_turns_it_Christmas() =>
        Chapter.Scenario("The owner turns it Christmas")
            .Given(Ev.Started(title: "Advent of Vibes", goal: 24))
            .When("Choose Theme", Pick("christmas"), ChooseThemeSlice.Decide)
            .Then(new ThemeChosen("c1", "christmas"));

    [Fact]
    public void Only_the_owner_can_change_the_look() =>
        Chapter.Scenario("Only the owner can change the look")
            .Given(Ev.Started())
            .When("Choose Theme", Pick("christmas", ownerKey: "someone-else"), ChooseThemeSlice.Decide)
            .ThenNothing("Only the person who started it can change its look.", nameof(ErrorKind.Forbidden));

    [Fact]
    public void Only_the_themes_there_are() =>
        Chapter.Scenario("Only the themes there are")
            .Given(Ev.Started())
            .When("Choose Theme", Pick("neon"), ChooseThemeSlice.Decide)
            .ThenNothing("Pick one of the themes.", nameof(ErrorKind.Invalid));

    [Fact]
    public void No_such_check() =>
        Chapter.Scenario("No such check")
            .Given()
            .When("Choose Theme", Pick("christmas", checkId: "nope"), ChooseThemeSlice.Decide)
            .ThenNothing("There is no such interest check.", nameof(ErrorKind.NotFound));
}
