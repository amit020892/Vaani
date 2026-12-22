namespace Vaani;

public sealed class App : MauiApplication
{
    protected override MauiWindow CreateWindow(IActivationState? activationState)
    {
        return new MauiWindow(new MainPage());
    }
}
