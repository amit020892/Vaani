#if ANDROID
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AndroidX.Core.App;

namespace Vaani.Platforms.Android;

[Service(
    Name = "com.amit020892.vaani.VoiceListeningForegroundService",
    Exported = false,
    ForegroundServiceType = ForegroundService.TypeMicrophone)]
public sealed class VoiceListeningForegroundService : Service
{
    public const string ChannelId = "vaani_voice_listening_channel";
    public const int NotificationId = 9001;
    public const string ActionStart = "com.amit020892.vaani.ACTION_START";
    public const string ActionUpdate = "com.amit020892.vaani.ACTION_UPDATE";
    public const string ActionStop = "com.amit020892.vaani.ACTION_STOP";
    public const string ExtraStatusText = "status_text";

    public static event Action? StopRequestedFromNotification;
    public static bool IsServiceRunning { get; private set; }

    public override IBinder? OnBind(Intent? intent) => null;

    public override void OnCreate()
    {
        base.OnCreate();
        EnsureNotificationChannel();
    }

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        var action = intent?.Action ?? ActionStart;
        var statusText = intent?.GetStringExtra(ExtraStatusText) ?? "Vaani is listening for voice commands...";

        if (action == ActionStop)
        {
            StopRequestedFromNotification?.Invoke();
            StopForeground(StopForegroundFlags.Remove);
            IsServiceRunning = false;
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        var notification = BuildNotification(statusText);

        if (action == ActionUpdate && IsServiceRunning)
        {
            var manager = NotificationManagerCompat.From(this);
            manager.Notify(NotificationId, notification);
            return StartCommandResult.Sticky;
        }

        if (Build.VERSION.SdkInt >= BuildVersionCodes.Q)
        {
            StartForeground(NotificationId, notification, ForegroundService.TypeMicrophone);
        }
        else
        {
            StartForeground(NotificationId, notification);
        }

        IsServiceRunning = true;
        return StartCommandResult.Sticky;
    }

    public override void OnDestroy()
    {
        IsServiceRunning = false;
        base.OnDestroy();
    }

    private void EnsureNotificationChannel()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O)
            return;

        var channel = new NotificationChannel(
            ChannelId,
            "Vaani Voice Listening",
            NotificationImportance.Low)
        {
            Description = "Keeps Vaani speech recognition active under Android battery optimization."
        };

        var notificationManager = GetSystemService(NotificationService) as NotificationManager;
        notificationManager?.CreateNotificationChannel(channel);
    }

    private Notification BuildNotification(string statusText)
    {
        var openAppIntent = new Intent(this, typeof(MainActivity));
        openAppIntent.SetFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);
        var contentPendingIntent = PendingIntent.GetActivity(
            this,
            0,
            openAppIntent,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);

        var stopIntent = new Intent(this, typeof(VoiceListeningForegroundService));
        stopIntent.SetAction(ActionStop);
        var stopPendingIntent = PendingIntent.GetService(
            this,
            1,
            stopIntent,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);

        return new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle("Vaani Voice Dialer")
            .SetContentText(statusText)
            .SetSmallIcon(Resource.Mipmap.appicon)
            .SetOngoing(true)
            .SetOnlyAlertOnce(true)
            .SetPriority(NotificationCompat.PriorityLow)
            .SetContentIntent(contentPendingIntent)
            .AddAction(0, "Stop", stopPendingIntent)
            .Build();
    }
}
#endif