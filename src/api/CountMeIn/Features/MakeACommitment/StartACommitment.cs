using CountMeIn.Domain;
using CountMeIn.Store;
using System.Globalization;
using System.Text.Json;
using EventStore.Core;
using ItsyBIT.Decisions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

/// <summary>Starts one where people say I will, not would I. Goal is null when the caller sent something that isn't a whole number. OwnerKey is the fresh raw key; only its hash is stored.</summary>
public sealed record StartACommitment(string? CheckId, string? Title, string? Pitch, int? Goal, string? ClosesOn, string OwnerKey, string Today);

public static class StartACommitmentSlice
{
    public static Decision Decide(IReadOnlyList<object> history, StartACommitment cmd)
    {
        if (!Ids.IsValidId(cmd.CheckId)) return Decision.Invalid("invalid checkId");
        var title = (cmd.Title ?? "").Trim();
        if (title.Length == 0) return Decision.Invalid("What's the idea called?");
        if (title.Length > Ids.MaxTitleLength) return Decision.Invalid($"The title must be {Ids.MaxTitleLength} characters or fewer");
        var pitch = (cmd.Pitch ?? "").Trim();
        if (pitch.Length > Ids.MaxPitchLength) return Decision.Invalid($"The pitch must be {Ids.MaxPitchLength} characters or fewer");

        if (cmd.Goal is not { } goal || goal < 1 || goal > Ids.MaxGoal)
            return Decision.Invalid($"How many people would make it worth doing? Between 1 and {Ids.MaxGoal}.");

        string? closesOn = string.IsNullOrWhiteSpace(cmd.ClosesOn) ? null : cmd.ClosesOn.Trim();
        if (closesOn is not null)
        {
            if (!DateOnly.TryParseExact(closesOn, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
                return Decision.Invalid("The closing date must look like 2026-12-31");
            if (string.CompareOrdinal(closesOn, cmd.Today) < 0)
                return Decision.Invalid("The closing date has already passed");
        }

        if (history.OfType<CheckStarted>().Any()) return Decision.Conflict("This commitment already exists");

        return Decision.Accept(new CommitmentStarted(cmd.CheckId!, title, pitch, goal, closesOn, Ids.Sha256Hex(cmd.OwnerKey)));
    }
}

public record StartACommitmentRequest(string? CheckId, string? Title, string? Pitch, JsonElement? Goal, string? ClosesOn);
public record StartACommitmentResponse(string CheckId, string OwnerKey);

public static class StartACommitmentEndpoint
{
    public static void Map(RouteGroupBuilder group) => group.MapPost("/commitments", Handle);

    private static async Task<IResult> Handle(StartACommitmentRequest req, HttpContext ctx, WriteLimits limits, ILockingEventStore store)
    {
        if (limits.Check(ctx, WriteGroup.StartCheck) is { } limited) return limited;
        // Ids reach the filesystem, so a bad one never gets as far as the store.
        if (!Ids.IsValidId(req.CheckId)) return Results.BadRequest(new { error = "invalid checkId" });

        int? goal = req.Goal is { ValueKind: JsonValueKind.Number } g && g.TryGetInt32(out var n) ? n : null;
        var ownerKey = Ids.NewOwnerKey();
        var cmd = new StartACommitment(req.CheckId, req.Title, req.Pitch, goal, req.ClosesOn, ownerKey, Ids.Today());

        var d = await CheckStore.Execute(store, req.CheckId!, history => StartACommitmentSlice.Decide(history, cmd));
        return d.ToResult(new StartACommitmentResponse(req.CheckId!, ownerKey));
    }
}
