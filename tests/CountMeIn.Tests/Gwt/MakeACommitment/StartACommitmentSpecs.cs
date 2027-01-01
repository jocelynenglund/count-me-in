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

    [Fact]
    public void A_commitments_id_with_odd_characters() =>
        Chapter.Scenario("A commitment's id with odd characters")
            .Given()
            .When("Start a commitment", new StartACommitment("run/1", "Run", "", 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("invalid checkId", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_commitments_title_cant_be_longer_than_120_characters() =>
        Chapter.Scenario("A commitment's title can't be longer than 120 characters")
            .Given()
            .When("Start a commitment", new StartACommitment("run", new string('a', 121), "", 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("The title must be 120 characters or fewer", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_commitments_pitch_cant_be_longer_than_1000_characters() =>
        Chapter.Scenario("A commitment's pitch can't be longer than 1000 characters")
            .Given()
            .When("Start a commitment", new StartACommitment("run", "Run", new string('a', 1001), 10, null, "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("The pitch must be 1000 characters or fewer", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_commitments_closing_date_must_look_like_2026_12_31() =>
        Chapter.Scenario("A commitment's closing date must look like 2026-12-31")
            .Given()
            .When("Start a commitment", new StartACommitment("run", "Run", "", 10, "31 December", "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("The closing date must look like 2026-12-31", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_commitment_cant_close_in_the_past() =>
        Chapter.Scenario("A commitment can't close in the past")
            .Given()
            .When("Start a commitment", new StartACommitment("run", "Run", "", 10, "2027-01-09", "k1", Jan10), StartACommitmentSlice.Decide)
            .ThenNothing("The closing date has already passed", nameof(ErrorKind.Invalid));
}
