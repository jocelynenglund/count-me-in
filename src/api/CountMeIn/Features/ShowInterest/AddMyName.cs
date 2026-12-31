using CountMeIn.Domain;
using CountMeIn.Store;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.ShowInterest;

/// <summary>Add my name: for someone who is in. Only the owner sees it.</summary>
public sealed record AddMyName(string CheckId, string? PersonId, string? Name);

public static class AddMyNameSlice
{
    public static Decision Decide(IReadOnlyList<object> history, AddMyName cmd)
    {
        if (!history.OfType<CheckStarted>().Any()) return Decision.NotFound("No such interest check");
        if (!Ids.IsValidId(cmd.PersonId) || !IsIn(history, cmd.PersonId!)) return Decision.Conflict("You're not counted in");
        var name = (cmd.Name ?? "").Trim();
        if (name.Length == 0) return Decision.Invalid("What's your name?");
        if (name.Length > Ids.MaxNameLength) return Decision.Invalid($"Your name must be {Ids.MaxNameLength} characters or fewer");

        return Decision.Accept(new NameAdded(cmd.CheckId, cmd.PersonId!, Ids.PersonHandle(cmd.CheckId, cmd.PersonId!), name));
    }

    /// <summary>The fold this rule needs: is the person in now (counted in or committed, and not left since)?</summary>
    private static bool IsIn(IReadOnlyList<object> history, string personId)
    {
        var isIn = false;
        foreach (var e in history)
        {
            if (e is InterestShown s && s.PersonId == personId || e is Committed c && c.PersonId == personId) isIn = true;
            else if (e is InterestWithdrawn w && w.PersonId == personId || e is CommitmentDropped d && d.PersonId == personId) isIn = false;
        }
        return isIn;
    }
}

public record AddMyNameRequest(string? PersonId, string? Name);

public static class AddMyNameEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/checks/{checkId}/name", Handle);

    private static async Task<IResult> Handle(string checkId, AddMyNameRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store)
    {
        if (limits.Check(ctx, WriteGroup.CountInOrWithdraw) is { } limited) return limited;
        if (!Ids.IsValidId(checkId)) return Results.NotFound(new { error = "No such interest check" });
        var cmd = new AddMyName(checkId, req.PersonId, req.Name);
        var d = await CheckStore.Execute(store, checkId, history => AddMyNameSlice.Decide(history, cmd));
        return d.ToResult();
    }
}
