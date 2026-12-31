using CountMeIn.Domain;
using CountMeIn.Store;
using System.Text.Json.Serialization;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CountMeIn.Features.WatchItGrow;

public sealed record WhoIsIn(string Name, bool LeftEmail);
/// <summary>Commitment is only there for one: then these are the people who are interested and haven't committed.</summary>
public sealed record WhosInView(IReadOnlyList<WhoIsIn> People, [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] bool? Commitment = null);

/// <summary>Who's In: who is in now, and whether they left an email (not the email). Who gave no name is Someone, so the list adds up to the count. Owner only.</summary>
public static class WhosIn
{
    public static WhosInView Project(IReadOnlyList<object> history) =>
        new(PeopleIn(history).Select(p => new WhoIsIn(p.Name ?? "Someone", !string.IsNullOrEmpty(p.Email))).ToList(),
            history.Any(e => e is CommitmentStarted or TurnedIntoACommitment) ? true : null);

    /// <summary>This view's fold: everyone who is in now, in the order they first joined, with their latest name and email.</summary>
    private static List<InterestShown> PeopleIn(IReadOnlyList<object> history)
    {
        var order = new List<string>();
        var latest = new Dictionary<string, InterestShown>();
        var isIn = new HashSet<string>();
        foreach (var e in history)
            switch (e)
            {
                case InterestShown s:
                    if (!latest.ContainsKey(s.PersonId)) order.Add(s.PersonId);
                    latest[s.PersonId] = s; isIn.Add(s.PersonId); break;
                case InterestWithdrawn w: isIn.Remove(w.PersonId); break;
                case Committed c: isIn.Remove(c.PersonId); break; // they are in Who has committed
                case CommitmentDropped d: isIn.Remove(d.PersonId); break;
                case NameAdded n when latest.TryGetValue(n.PersonId, out var s): latest[n.PersonId] = s with { Name = n.Name }; break;
            }
        return order.Where(isIn.Contains).Select(id => latest[id]).ToList();
    }

    public static void Map(RouteGroupBuilder g) => g.MapGet("/checks/{checkId}/views/whos-in", Handle);

    private static async Task<IResult> Handle(string checkId, HttpRequest http, IEventStore store)
    {
        if (!Ids.IsValidId(checkId)) return Results.BadRequest(new { error = "invalid checkId" });
        var events = await CheckStore.Read(store, checkId);
        if (events.Count == 0) return Results.NotFound(new { error = "No such interest check" });
        var history = CheckStore.Unwrap(events);
        var owner = history.OfType<CheckStarted>().FirstOrDefault()?.OwnerKeyHash;
        if (!Ids.OwnerKeyMatches(http.Headers[Ids.OwnerKeyHeader].ToString(), owner))
            return Results.Json(new { error = "Only the owner can see this" }, statusCode: 403);
        return Results.Ok(Project(history));
    }
}
