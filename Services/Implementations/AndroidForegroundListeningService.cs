#if ANDROID
using Android.Content;
using Android.OS;
using Vaani.Platforms.Android;
#endif
using Microsoft.Maui.ApplicationModel;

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

    public async Task StartAsync(string statusText = "Listening in background...")
    {
#if ANDROID
        if (Build.VERSION.SdkInt >= BuildVersionCodes.Tiramisu)
        {
            var status = await Permissions.RequestAsync<Permissions.PostNotifications>();
            if (status != PermissionStatus.Granted)
                return;
        }

        var context = Platform.AppContext;
        var intent = new Intent(context, typeof(VoiceListeningForegroundService));
        intent.SetAction(VoiceListeningForegroundService.ActionStart);
        intent.PutExtra(VoiceListeningForegroundService.ExtraStatusText, statusText);

        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
            context.StartForegroundService(intent);
        else
            context.StartService(intent);
#else
        await Task.CompletedTask;
#endif
    }

    public void UpdateStatus(string statusText)
    {
#if ANDROID
        if (!VoiceListeningForegroundService.IsServiceRunning)
            return;

        var context = Platform.AppContext;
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
        var intent = new Intent(context, typeof(VoiceListeningForegroundService));
        intent.SetAction(VoiceListeningForegroundService.ActionStop);
        context.StartService(intent);
#endif
    }
}