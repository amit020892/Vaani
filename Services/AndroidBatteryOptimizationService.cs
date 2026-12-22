#if ANDROID
using Android.Content;
using Android.OS;
using Android.Provider;
using Android.Net;
#endif
using Microsoft.Maui.ApplicationModel;

namespace Vaani.Services;

public sealed class AndroidBatteryOptimizationService : IBatteryOptimizationService
{
    public bool IsIgnoringBatteryOptimizations()
    {
#if ANDROID
        if (Build.VERSION.SdkInt < BuildVersionCodes.M)
            return true;

        var pm = Platform.AppContext.GetSystemService(Context.PowerService) as PowerManager;
        return pm?.IsIgnoringBatteryOptimizations(Platform.AppContext.PackageName) ?? false;
#else
        return true;
#endif
    }

    public void RequestIgnoreBatteryOptimizations()
    {
#if ANDROID
        if (Build.VERSION.SdkInt < BuildVersionCodes.M)
            return;

        try
        {
            var intent = new Intent(Settings.ActionRequestIgnoreBatteryOptimizations);
            intent.SetData(Android.Net.Uri.Parse($"package:{Platform.AppContext.PackageName}"));
            intent.AddFlags(ActivityFlags.NewTask);
            Platform.AppContext.StartActivity(intent);
        }
        catch
        {
            OpenBatterySettings();
        }
#endif
    }

    public void OpenBatterySettings()
    {
#if ANDROID
        try
        {
            var intent = new Intent(Settings.ActionIgnoreBatteryOptimizationSettings);
            intent.AddFlags(ActivityFlags.NewTask);
            Platform.AppContext.StartActivity(intent);
        }
        catch
        {
            var appIntent = new Intent(Settings.ActionApplicationDetailsSettings);
            appIntent.SetData(Android.Net.Uri.Parse($"package:{Platform.AppContext.PackageName}"));
            appIntent.AddFlags(ActivityFlags.NewTask);
            Platform.AppContext.StartActivity(appIntent);
        }
#endif
    }

    public string GetManufacturerGuidance()
    {
#if ANDROID
        var manufacturer = (Build.Manufacturer ?? string.Empty).ToLowerInvariant();
        if (manufacturer.Contains("xiaomi") || manufacturer.Contains("redmi") || manufacturer.Contains("poco"))
            return "MIUI/HyperOS: Enable Autostart and set Battery Saver to No restrictions.";
        if (manufacturer.Contains("samsung"))
            return "One UI: Add Vaani to Never sleeping apps under Device care > Battery.";
        if (manufacturer.Contains("oppo") || manufacturer.Contains("realme") || manufacturer.Contains("oneplus"))
            return "ColorOS/OxygenOS: Allow Auto-launch and disable battery optimization in App info.";
        if (manufacturer.Contains("vivo"))
            return "FuntouchOS: Enable High background power consumption and Autostart.";
#endif
        return "Set Battery usage to Unrestricted in Android App info for reliable voice & call intents.";
    }
}
