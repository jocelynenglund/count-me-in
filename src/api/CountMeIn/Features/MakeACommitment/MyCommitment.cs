using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.MakeACommitment;

public sealed record MyCommitmentView(string Status, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Name = null);

/// <summary>My commitment: open (can commit), interested (counted in before it became a commitment, so ask), committed, or closed. Committed wins over closed.</summary>
public static class MyCommitment
{
    public static MyCommitmentView Project(IReadOnlyList<object> history, string? personId, string today)
    {
        var (status, name, closesOn, byOwner) = ("open", (string?)null, (string?)null, false);
        foreach (var e in history)
            switch (e)
            {
                case CheckStarted s: closesOn = s.ClosesOn; break;
                case ClosingDateChanged c: closesOn = c.ClosesOn; break;
                case InterestCheckClosed: byOwner = true; break;
                case InterestShown s when s.PersonId == personId: (status, name) = ("interested", s.Name); break;
                case NameAdded n when n.PersonId == personId: name = n.Name; break;
                case Committed c when c.PersonId == personId: status = "committed"; break;
                case InterestWithdrawn w when w.PersonId == personId: (status, name) = ("open", null); break;
                case CommitmentDropped d when d.PersonId == personId: (status, name) = ("open", null); break;
            }
        var closed = byOwner || (closesOn is not null && string.CompareOrdinal(closesOn, today) < 0);
        return status == "committed" ? new(status, name) : new(closed ? "closed" : status);
    }

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/my-commitment", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        var person = http.Headers[Ids.PersonIdHeader].ToString();
        return Results.Ok(Project(history, Ids.IsValidId(person) ? person : null, Ids.Today()));
    }
}
