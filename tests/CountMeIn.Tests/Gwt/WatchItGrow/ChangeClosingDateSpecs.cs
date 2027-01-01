using CountMeIn.Domain;
using CountMeIn.Features.WatchItGrow;

namespace CountMeIn.Tests.Specs;

/// <summary>Change Closing Date: the plan's six scenarios (slice S8).</summary>
public class ChangeClosingDateSpecs
{
    static readonly HistoryChapter Chapter = new("Watch it grow");

    static ChangeClosingDate Move(string? closesOn, string today = "2026-11-20", string ownerKey = "k1") => new("c1", ownerKey, closesOn, today);

    [Fact]
    public void The_owner_moves_the_deadline() =>
        Chapter.Scenario("The owner moves the deadline")
            .Given(Ev.Started(closesOn: "2026-11-28"))
            .When("Change Closing Date", Move("2026-11-30"), ChangeClosingDateSlice.Decide)
            .Then(new ClosingDateChanged("c1", "2026-11-30"));

    [Fact]
    public void A_deadline_that_passed_can_still_move() =>
        Chapter.Scenario("A deadline that passed can still move, and the check opens again")
            .Given(Ev.Started(closesOn: "2026-11-28"))
            .When("Change Closing Date", Move("2026-12-05", today: "2026-11-29"), ChangeClosingDateSlice.Decide)
            .Then(new ClosingDateChanged("c1", "2026-12-05"));

    [Fact]
    public void No_deadline_at_all() =>
        Chapter.Scenario("No deadline at all")
            .Given(Ev.Started(closesOn: "2026-11-28"))
            .When("Change Closing Date", Move(null), ChangeClosingDateSlice.Decide)
            .Then(new ClosingDateChanged("c1", null));

    [Fact]
    public void Only_the_owner_can_change_the_date() =>
        Chapter.Scenario("Only the owner can change the date")
            .Given(Ev.Started())
            .When("Change Closing Date", Move("2026-11-30", ownerKey: "someone-else"), ChangeClosingDateSlice.Decide)
            .ThenNothing("Only the person who started it can change its date.", nameof(ErrorKind.Forbidden));

    [Fact]
    public void Not_a_date_in_the_past() =>
        Chapter.Scenario("Not a date in the past")
            .Given(Ev.Started())
            .When("Change Closing Date", Move("2026-11-19"), ChangeClosingDateSlice.Decide)
            .ThenNothing("Pick a date from today on.", nameof(ErrorKind.Invalid));

    [Fact]
    public void A_check_you_closed_stays_closed() =>
        Chapter.Scenario("A check you closed stays closed")
            .Given(Ev.Started(), Ev.Closed())
            .When("Change Closing Date", Move("2026-11-30"), ChangeClosingDateSlice.Decide)
            .ThenNothing("You closed this one.", nameof(ErrorKind.Conflict));

    [Fact]
    public void No_check_to_change_the_date_of() =>
        Chapter.Scenario("No check to change the date of")
            .Given()
            .When("Change Closing Date", new ChangeClosingDate("nope", "k1", "2026-11-30", "2026-11-20"), ChangeClosingDateSlice.Decide)
            .ThenNothing("There is no such interest check.", nameof(ErrorKind.NotFound));

    [Fact]
    public void A_new_closing_date_must_look_like_2026_12_31() =>
        Chapter.Scenario("A new closing date must look like 2026-12-31")
            .Given(Ev.Started())
            .When("Change Closing Date", Move("31 December"), ChangeClosingDateSlice.Decide)
            .ThenNothing("The closing date must look like 2026-12-31", nameof(ErrorKind.Invalid));
}
