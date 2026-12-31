using System.Text.Json;
using CountMeIn.Domain;

namespace CountMeIn.Store;

/// <summary>Where a browser takes notifications: what its push subscription says.</summary>
public sealed record PushAddress(string Endpoint, string P256dh, string Auth)
{
    // Nobody may aim the host at an address of their choosing: only the browsers' own notification services.
    private static readonly string[] Services =
        ["fcm.googleapis.com", "android.googleapis.com", "updates.push.services.mozilla.com", ".push.services.mozilla.com", ".push.apple.com", ".notify.windows.com"];

    public static bool IsAllowed(string? endpoint) =>
        endpoint is { Length: <= 1000 } && Uri.TryCreate(endpoint, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.IsDefaultPort && uri.UserInfo == ""
        && Services.Any(s => s.StartsWith('.') ? uri.Host.ToLowerInvariant().EndsWith(s) : uri.Host.ToLowerInvariant() == s);

    /// <summary>From the browser's PushSubscription as JSON ({endpoint, keys: {p256dh, auth}}); null when it isn't one we send to.</summary>
    public static PushAddress? Parse(JsonElement? subscription)
    {
        if (subscription is not { ValueKind: JsonValueKind.Object } s || !s.TryGetProperty("keys", out var keys) || keys.ValueKind != JsonValueKind.Object) return null;
        var (endpoint, p256dh, auth) = (Text(s, "endpoint"), Text(keys, "p256dh"), Text(keys, "auth"));
        return IsAllowed(endpoint) && p256dh is { Length: > 0 and <= 200 } && auth is { Length: > 0 and <= 100 } ? new(endpoint!, p256dh, auth) : null;
    }

    private static string? Text(JsonElement o, string name) => o.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}

/// <summary>The addresses of those who want reminders: one small file each (check.person.json), so the clock only looks at checks that have
/// any, and forgetting one deletes it for good.</summary>
public sealed class ReminderAddresses(ModuleData data)
{
    private string PathOf(string checkId, string personId) => Path.Combine(data.Folder("addresses"), $"{checkId}.{personId}.json");

    public void Remember(string checkId, string personId, PushAddress address) => ModuleData.Write(PathOf(checkId, personId), JsonSerializer.Serialize(address));

    public void Forget(string checkId, string personId)
    {
        if (Ids.IsValidId(checkId) && Ids.IsValidId(personId)) File.Delete(PathOf(checkId, personId));
    }

    public PushAddress? Find(string checkId, string personId)
    {
        try { return JsonSerializer.Deserialize<PushAddress>(File.ReadAllText(PathOf(checkId, personId))); }
        catch (Exception e) when (e is IOException or JsonException) { return null; }
    }

    /// <summary>The checks someone has an address for.</summary>
    public IReadOnlyList<string> Checks() =>
        Directory.EnumerateFiles(data.Folder("addresses"), "*.json").Select(f => Path.GetFileName(f).Split('.')[0]).Distinct().ToList();
}
