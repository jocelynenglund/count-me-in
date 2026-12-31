using System.Net;
using System.Text.Json;
using Lib.Net.Http.WebPush;
using Lib.Net.Http.WebPush.Authentication;

namespace CountMeIn.Store;

public sealed record PushNote(string Title, string Body, string Url);

/// <summary>Gone: this address will never work again. Retry: the service is busy.</summary>
public enum PushOutcome { Sent, Gone, Retry }

public interface IPushSender
{
    Task<PushOutcome> Send(PushAddress address, PushNote note, CancellationToken ct);
}

/// <summary>Browser notifications (Web Push), encrypted for the one browser they go to. The same way shopPING sends its pings.</summary>
public sealed class WebPushSender(VapidKeys keys) : IPushSender
{
    private static readonly HttpClient Http = new(new HttpClientHandler { AllowAutoRedirect = false }) { Timeout = TimeSpan.FromSeconds(15) };
    private PushServiceClient? _client;

    public async Task<PushOutcome> Send(PushAddress address, PushNote note, CancellationToken ct)
    {
        if (!PushAddress.IsAllowed(address.Endpoint)) return PushOutcome.Gone;
        try
        {
            var to = new PushSubscription { Endpoint = address.Endpoint };
            to.SetKey(PushEncryptionKeyName.P256DH, address.P256dh);
            to.SetKey(PushEncryptionKeyName.Auth, address.Auth);
            var message = new PushMessage(JsonSerializer.Serialize(new { title = note.Title, body = note.Body, url = note.Url })) { Urgency = PushMessageUrgency.High, TimeToLive = 3600 };
            await Client().RequestPushMessageDeliveryAsync(to, message, ct);
            return PushOutcome.Sent;
        }
        catch (PushServiceClientException e)
        {
            // Only 404 and 410 mean the browser took the address back. Anything else may be ours to fix, so the address stays.
            return e.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone ? PushOutcome.Gone : PushOutcome.Retry;
        }
        catch (Exception e) when (e is HttpRequestException or IOException || e is TaskCanceledException && !ct.IsCancellationRequested) { return PushOutcome.Retry; }
        catch (Exception e) when (e is not OperationCanceledException) { return PushOutcome.Gone; } // keys that aren't keys
    }

    private PushServiceClient Client()
    {
        if (_client is not null) return _client;
        var (pub, priv) = keys.Get();
        return _client = new PushServiceClient(Http) { DefaultAuthentication = new VapidAuthentication(pub, priv) { Subject = "https://countmein.itsybit.se" } };
    }
}
