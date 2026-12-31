using CountMeIn.Domain;
using CountMeIn.Features.WatchItGrow;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Ev;

namespace CountMeIn.Tests.Specs;

public class WhosInSpecs
{
    static readonly HistoryChapter Chapter = new("Owner page, one view per part");

    [Fact]
    public void Whos_in_now_and_who_left_an_email() =>
        Chapter.Scenario("Who's in now, and who left an email")
            .Given(Started(), In("c1", "p1", "Ana", "ana@example.com"), In("c1", "p2", "Ben"), In("c1", "p3", "Dev", "dev@example.com"), Out("c1", "p3"))
            .ThenView("Who's In", h => WhosIn.Project(h), new WhosInView([new("Ana", true), new("Ben", false)]));

    [Fact]
    public void Nobody_yet() =>
        Chapter.Scenario("Nobody yet")
            .Given(Started())
            .ThenView("Who's In", h => WhosIn.Project(h), new WhosInView([]));

    [Fact]
    public void Ann_gave_a_name_one_person_didnt() =>
        Chapter.Scenario("Ann gave a name, one person didn't")
            .Given(Started(), Tapped("c1", "p1"), Named("c1", "p1", "Ann"), Tapped("c1", "p2"))
            .ThenView("Who's In", h => WhosIn.Project(h), new WhosInView([new("Ann", false), new("Someone", false)]));

    [Fact]
    public void Only_those_who_have_not_committed_yet() =>
        Chapter.Scenario("Only those who have not committed yet")
            .Given(Commitments.Eve, Commitments.Interested("p1", "Ann"), Commitments.Interested("p2", "Bo"), Commitments.Turned(), Commitments.Commits("p1"))
            .ThenView("Who's In", h => WhosIn.Project(h), new WhosInView([new("Bo", false)], true));
}
