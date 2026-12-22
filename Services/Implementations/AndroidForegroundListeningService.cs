namespace Vaani.Services;

public sealed class AndroidForegroundListeningService : IForegroundListeningService
{
    public bool IsRunning
    {
        get
        {
#if ANDROID
            return VoiceListeningForegroundService.IsServiceRunning;
#else
            return false;
#endif
        }
    }

    public Task StartAsync(string statusText = "Listening in background...")
    {
#if ANDROID
        var context = Platform.AppContext
            ?? throw new InvalidOperationException("Android application context is unavailable.");

        var intent = new Intent(context, typeof(VoiceListeningForegroundService));
        intent.SetAction(VoiceListeningForegroundService.ActionStart);
        intent.PutExtra(VoiceListeningForegroundService.ExtraStatusText, statusText);

        // POST_NOTIFICATIONS controls drawer visibility on Android 13+, not whether
        // an app may start a foreground service. Do not block microphone startup
        // when the user declines notification permission.
        context.StartForegroundService(intent);
#endif
        return Task.CompletedTask;
    }

    public void UpdateStatus(string statusText)
    {
#if ANDROID
        if (!VoiceListeningForegroundService.IsServiceRunning)
            return;

        var context = Platform.AppContext;
        if (context is null)
            return;

        var intent = new Intent(context, typeof(VoiceListeningForegroundService));
        intent.SetAction(VoiceListeningForegroundService.ActionUpdate);
        intent.PutExtra(VoiceListeningForegroundService.ExtraStatusText, statusText);
        context.StartService(intent);
#endif
    }

    public void Stop()
    {
#if ANDROID
        var context = Platform.AppContext;
        if (context is null)
            return;

        var intent = new Intent(context, typeof(VoiceListeningForegroundService));
        intent.SetAction(VoiceListeningForegroundService.ActionStop);
        context.StartService(intent);
#endif
    }
}
