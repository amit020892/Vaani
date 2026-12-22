using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using System;
using System.Threading.Tasks;

namespace Vaani;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
        {
            ShowError("UnhandledException", e.ExceptionObject?.ToString() ?? "Unknown error");
        };
        TaskScheduler.UnobservedTaskException += (s, e) =>
        {
            ShowError("UnobservedTaskException", e.Exception?.ToString() ?? "Unknown error");
            e.SetObserved();
        };
        AndroidEnvironment.UnhandledExceptionRaiser += (s, e) =>
        {
            ShowError("AndroidUnhandledException", e.Exception?.ToString() ?? "Unknown error");
            e.Handled = true;
        };

        try
        {
            base.OnCreate(savedInstanceState);
        }
        catch (Exception ex)
        {
            ShowError("OnCreate Exception", ex.ToString());
        }
    }

    private void ShowError(string title, string details)
    {
        RunOnUiThread(() =>
        {
            var scroll = new ScrollView(this);
            var tv = new TextView(this)
            {
                Text = $"{title}\n\n{details}",
                TextSize = 12f
            };
            tv.SetTextColor(global::Android.Graphics.Color.White);
            tv.SetBackgroundColor(global::Android.Graphics.Color.ParseColor("#7F1D1D"));
            tv.SetPadding(32, 64, 32, 32);
            scroll.AddView(tv);
            SetContentView(scroll);
        });
    }
}
