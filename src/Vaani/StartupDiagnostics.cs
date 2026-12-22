namespace Vaani;

/// <summary>
/// Records native startup milestones and notifies the MAUI page after the
/// root Blazor component has completed its first render.
/// </summary>
public static class StartupDiagnostics
{
    public static event Action? BlazorRendered;

    public static void MarkBlazorRendered()
    {
        BlazorRendered?.Invoke();
    }

    public static void Log(string message)
    {
#if ANDROID
        Android.Util.Log.Info("VaaniStartup", message);
#else
        System.Diagnostics.Debug.WriteLine($"VaaniStartup: {message}");
#endif
    }
}
