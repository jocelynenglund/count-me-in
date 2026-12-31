namespace CountMeIn.Domain;

// The events of one interest check, as plain records. Property names are the stored payload's
// (camelCase) fields, so streams written before the rules moved here still read back.
// Null fields are not written (an absent name, email or closing date stays absent).

/// <summary>What every check starts with, whichever kind it is. Close, closing date and look only need this.</summary>
public abstract record CheckStarted(string CheckId, string Title, string Pitch, int Goal, string? ClosesOn, string OwnerKeyHash);

/// <summary>Would you? People count themselves in.</summary>
public sealed record InterestCheckStarted(string CheckId, string Title, string Pitch, int Goal, string? ClosesOn, string OwnerKeyHash)
    : CheckStarted(CheckId, Title, Pitch, Goal, ClosesOn, OwnerKeyHash);

/// <summary>I will. People commit.</summary>
public sealed record CommitmentStarted(string CheckId, string Title, string Pitch, int Goal, string? ClosesOn, string OwnerKeyHash)
    : CheckStarted(CheckId, Title, Pitch, Goal, ClosesOn, OwnerKeyHash);

/// <summary>The owner turned an interest check into a commitment. Nobody is committed by it: they are asked.</summary>
public sealed record TurnedIntoACommitment(string CheckId, string On);

public sealed record Committed(string CheckId, string PersonId, string Person, string On);

public sealed record CommitmentDropped(string CheckId, string PersonId, string Person, string On);

public sealed record MarkedOnTrack(string CheckId, string PersonId, string Person, string On);

public sealed record MarkedCompleted(string CheckId, string PersonId, string Person, string On);

/// <summary>Day is a weekday, only for "every week". Time is HH:mm where the person lives. At is when they chose (UTC), so a time
/// that passed just before isn't sent. The browser's notification address is not here: it is kept in a file that can be deleted.</summary>
public sealed record RemindersChosen(string CheckId, string PersonId, string HowOften, string? Day, string Time, string TimeZone, string? At = null);

public sealed record RemindersStopped(string CheckId, string PersonId);

/// <summary>Date is the day where the person lives.</summary>
public sealed record ReminderSent(string CheckId, string PersonId, string Date);

public sealed record InterestShown(string CheckId, string PersonId, string Person, string? Name, string? Email, string On);

/// <summary>Someone who counted in with one tap gave their name afterwards. Theirs until they leave.</summary>
public sealed record NameAdded(string CheckId, string PersonId, string Person, string Name);

public sealed record InterestWithdrawn(string CheckId, string PersonId, string Person, string On);

public sealed record InterestCheckClosed(string CheckId, string On);

public sealed record ThemeChosen(string CheckId, string Theme);

public sealed record ClosingDateChanged(string CheckId, string? ClosesOn);
