using CountMeIn.Features.HowItsGoing;
using CountMeIn.Features.MakeACommitment;
using CountMeIn.Features.PickALook;
using CountMeIn.Features.RemindMe;
using CountMeIn.Features.ShowInterest;
using CountMeIn.Features.StartAnInterestCheck;
using CountMeIn.Features.WatchItGrow;
using CountMeIn.Store;
using EventStore.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace CountMeIn;

/// <summary>
/// Count me in: the store and the privacy guards. The browser runs the business
/// rules; this module keeps one stream per interest check and decides who may see
/// which fields of it.
/// </summary>
public class CountMeInModule : IModule
{
    public const string Prefix = "/api/countmein";

    /// <summary>The module name in storage. Add it to <c>FolderStoreModules</c> in the host's appsettings.json.</summary>
    public const string Module = "countmein";

    public string Name => "CountMeIn";

    public string RoutePrefix => Prefix;

    // Called straight from browsers; the privacy guards are the owner key and the field filtering.
    public bool RequiresApiKey => false;

    public void ConfigureServices(IServiceCollection services, IConfiguration config)
    {
        // One in-memory limiter for the open writes (a test may register its own first).
        services.TryAddSingleton<WriteLimits>();
        // Reminders: browser notifications, sent once a minute at most, and only for checks where someone asked for them.
        services.TryAddSingleton(ModuleData.From(config));
        services.TryAddSingleton<VapidKeys>();
        services.TryAddSingleton<ReminderAddresses>();
        services.TryAddSingleton<IPushSender>(sp => new WebPushSender(sp.GetRequiredService<VapidKeys>()));
        services.AddSingleton(sp => new ReminderClock(sp.GetRequiredService<ILockingEventStore>(), sp.GetRequiredService<IPushSender>(), sp.GetRequiredService<ReminderAddresses>(),
            TimeProvider.System, sp.GetRequiredService<ILogger<ReminderClock>>()));
        services.AddHostedService(sp => sp.GetRequiredService<ReminderClock>());
    }

    public void MapEndpoints(WebApplication app)
    {
        var group = app.MapGroup(Prefix);

        StartInterestCheckEndpoint.Map(group);
        GetEvents.Map(group);
        GetOwnerEvents.Map(group);
        CountMeInEndpoint.Map(group);
        ChangeMyMindEndpoint.Map(group);
        CountMeInWithOneTapEndpoint.Map(group);
        AddMyNameEndpoint.Map(group);
        CloseInterestCheckEndpoint.Map(group);
        ChooseThemeEndpoint.Map(group);
        ChangeClosingDateEndpoint.Map(group);
        LookChoices.Map(group);
        StartForm.Map(group);
        MyInterestChecks.Map(group);
        PitchCard.Map(group);
        PitchCount.Map(group);
        MyPlace.Map(group);
        PitchLook.Map(group);
        OwnerProgress.Map(group);
        SignupsPerDay.Map(group);
        WhosIn.Map(group);
        ReachablePeople.Map(group);
        ClosingDate.Map(group);
        CloseState.Map(group);
        StartACommitmentEndpoint.Map(group);
        CommitEndpoint.Map(group);
        DropMyCommitmentEndpoint.Map(group);
        TurnIntoACommitmentEndpoint.Map(group);
        MyCommitment.Map(group);
        CommitmentCount.Map(group);
        MarkOnTrackEndpoint.Map(group);
        MarkCompletedEndpoint.Map(group);
        MyProgress.Map(group);
        ProgressTogether.Map(group);
        WhoHasCommitted.Map(group);
        ChooseRemindersEndpoint.Map(group);
        StopRemindersEndpoint.Map(group);
        MyReminders.Map(group);
        // Which release the host runs: the web deploy waits for its tag here before it uploads the pages (API ships before web).
        group.MapGet("/version", () => Results.Ok(new { version = typeof(CountMeInModule).Assembly.GetName().Version?.ToString(3) }));
    }
}
