using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class TurnIntoACommitmentSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void _27_are_interested_time_to_do_it() =>
        Chapter.Scenario("27 are interested, time to do it")
            .Given(Eve)
            .When("Turn into a commitment", new TurnIntoACommitment("eve", "k1", Jan10), TurnIntoACommitmentSlice.Decide)
            .Then(Turned());

    [Fact]
    public void It_already_is_one() =>
        Chapter.Scenario("It already is one")
            .Given(Run)
            .When("Turn into a commitment", new TurnIntoACommitment("run", "k1", Jan10), TurnIntoACommitmentSlice.Decide)
            .ThenNothing();

    [Fact]
    public void Only_the_owner_can_turn_it() =>
        Chapter.Scenario("Only the owner can turn it")
            .Given(Eve)
            .When("Turn into a commitment", new TurnIntoACommitment("eve", "k2", Jan10), TurnIntoACommitmentSlice.Decide)
            .ThenNothing("Only the owner can do this", nameof(ErrorKind.Forbidden));

    [Fact]
    public void A_closed_check_stays_as_it_is() =>
        Chapter.Scenario("A closed check stays as it is")
            .Given(Eve, ClosedOf("eve"))
            .When("Turn into a commitment", new TurnIntoACommitment("eve", "k1", Jan10), TurnIntoACommitmentSlice.Decide)
            .ThenNothing("This interest check has closed", nameof(ErrorKind.Conflict));

    [Fact]
    public void No_check_to_turn_into_one() =>
        Chapter.Scenario("No check to turn into one")
            .Given()
            .When("Turn into a commitment", new TurnIntoACommitment("nope", "k1", Jan10), TurnIntoACommitmentSlice.Decide)
            .ThenNothing("No such interest check", nameof(ErrorKind.NotFound));
}
