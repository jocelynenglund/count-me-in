using System.Security.Cryptography;
using System.Text.Json;

namespace CountMeIn.Store;

/// <summary>
/// The module's VAPID key pair. Made lazily the first time the public key is asked for, and kept in the module's
/// own data folder with owner-only permission. Never in events, never logged; only the public half ever leaves (GET /push-key).
/// </summary>
public sealed class VapidKeys(ModuleData data)
{
    private readonly object _lock = new();
    private (string Public, string Private)? _keys;

    public string PublicKey => Get().Public;

    internal (string Public, string Private) Get()
    {
        lock (_lock)
        {
            if (_keys is { } cached) return cached;
            var path = Path.Combine(data.Folder(), "vapid.json");
            if (File.Exists(path))
            {
                try
                {
                    using var doc = JsonDocument.Parse(File.ReadAllText(path));
                    var pub = doc.RootElement.GetProperty("public").GetString();
                    var priv = doc.RootElement.GetProperty("private").GetString();
                    if (!string.IsNullOrEmpty(pub) && !string.IsNullOrEmpty(priv)) return (_keys = (pub, priv)).Value;
                }
                catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException) { /* unreadable: make a new pair below */ }
            }
            _keys = Generate();
            ModuleData.Write(path, JsonSerializer.Serialize(new { @public = _keys.Value.Public, @private = _keys.Value.Private }));
            return _keys.Value;
        }
    }

    /// <summary>A P-256 pair as Web Push wants it: the public key as the uncompressed point (65 bytes), the private key as its 32-byte scalar, both base64url.</summary>
    internal static (string Public, string Private) Generate()
    {
        using var ec = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var p = ec.ExportParameters(true);
        var pub = new byte[65];
        pub[0] = 4;
        p.Q.X!.CopyTo(pub, 1);
        p.Q.Y!.CopyTo(pub, 33);
        return (Base64Url(pub), Base64Url(p.D!));
    }

    public static string Base64Url(byte[] bytes) => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
