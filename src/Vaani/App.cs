namespace Vaani;

public sealed class App : MauiApplication
{
    protected override MauiWindow CreateWindow(IActivationState? activationState)
    {
        StartupDiagnostics.Log("App.CreateWindow entered.");

        var page = new MainPage();
        StartupDiagnostics.Log(
            $"App.CreateWindow created MainPage; content={page.Content?.GetType().FullName ?? "null"}.");

        return new MauiWindow(page);
    }
}
