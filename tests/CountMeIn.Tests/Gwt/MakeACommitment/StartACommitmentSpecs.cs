using CountMeIn.Domain;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Store;
using static CountMeIn.Tests.Specs.Commitments;

namespace CountMeIn.Tests.Specs;

public class StartACommitmentSpecs
{
    static readonly HistoryChapter Chapter = new("Make a commitment");

    [Fact]
    public void A_resolution_to_share() =>
        Chapter.Scenario("A resolution to share")
            .Given()
            .When("Start a commitment", new StartACommitment("run", "Run 5 km before summer", "", 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .Then(Run);

    [Fact]
    public void No_title() =>
        Chapter.Scenario("No title")
            .Given()
            .When("Start a commitment", new StartACommitment("run", null, "", 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("What's the idea called?", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_commitment_needs_a_goal() =>
        Chapter.Scenario("A commitment needs a goal")
            .Given()
            .When("Start a commitment", new StartACommitment("run", "Run", "", 0, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("How many people would make it worth doing? Between 1 and 100000.", nameof(ErrorKind.Invalid));

    [Fact]
    public void That_id_is_taken() =>
        Chapter.Scenario("That id is taken")
            .Given(Bbq)
            .When("Start a commitment", new StartACommitment("bbq", "Run", "", 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("This commitment already exists", nameof(ErrorKind.Conflict));
}
