using Android.App;
using Android.Content.PM;
using Android.Runtime;
using Vaani.Services;

namespace Vaani;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    private static bool _exceptionHandlersRegistered;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        RegisterGlobalCrashHandlers();
        base.OnCreate(savedInstanceState);

        // Keep screen awake briefly while the user is actively interacting with the dialer UI.
        Window?.AddFlags(Android.Views.WindowManagerFlags.KeepScreenOn);

        _ = Task.Run(async () =>
        {
            await Task.Delay(1500);
            var reporter = IPlatformApplication.Current?.Services.GetService<ICrashReportService>() ?? new CrashReportService();
            MainThread.BeginInvokeOnMainThread(async () => await reporter.FlushPendingReportsAsync());
        });
    }

    private static void RegisterGlobalCrashHandlers()
    {
        if (_exceptionHandlersRegistered)
            return;

        _exceptionHandlersRegistered = true;
        AndroidEnvironment.UnhandledExceptionRaiser += (_, args) =>
        {
            var reporter = IPlatformApplication.Current?.Services.GetService<ICrashReportService>() ?? new CrashReportService();
            reporter.SaveCrashReportAsync("AndroidEnvironment.UnhandledExceptionRaiser", args.Exception).GetAwaiter().GetResult();
            _ = reporter.EmailCrashReportAsync();
        };
    }
}
