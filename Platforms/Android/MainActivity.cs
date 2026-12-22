using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Widget;

namespace Vaani;

[Activity(
    Theme = "@android:style/Theme.Material.Light.NoActionBar",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        try
        {
            base.OnCreate(savedInstanceState);
        }
        catch (System.Exception ex)
        {
            var tv = new TextView(this)
            {
                Text = $"Vaani Startup Crash:\n\n{ex}",
                TextSize = 12f
            };
            tv.SetPadding(32, 64, 32, 32);
            SetContentView(tv);
        }
    }
}
