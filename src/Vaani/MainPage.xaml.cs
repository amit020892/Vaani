using Microsoft.Maui.Controls;

namespace Vaani;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        StartupDiagnostics.BlazorRendered += OnBlazorRendered;

        VaaniBlazorWebView.HandlerChanged += (_, _) =>
            SetStartupStatus("MAUI created the BlazorWebView handler.");

        VaaniBlazorWebView.Loaded += (_, _) =>
            SetStartupStatus("BlazorWebView was added to the native visual tree.");

        VaaniBlazorWebView.BlazorWebViewInitializing += (_, _) =>
            SetStartupStatus("Native WebView initialization started.");

        VaaniBlazorWebView.BlazorWebViewInitialized += (_, args) =>
            SetStartupStatus(
                $"Native WebView initialized ({args.WebView?.GetType().FullName ?? "unknown type"}). Waiting for Blazor.");

        SetStartupStatus(
            $"MainPage constructed. HostPage={VaaniBlazorWebView.HostPage}; content={Content?.GetType().FullName ?? "null"}.");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        StartupDiagnostics.Log("MainPage.OnAppearing.");
    }

    protected override void OnDisappearing()
    {
        StartupDiagnostics.Log("MainPage.OnDisappearing.");
        base.OnDisappearing();
    }

    private void OnBlazorRendered()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            StartupOverlay.IsVisible = false;
            StartupDiagnostics.Log("Blazor root component completed its first render.");
        });
    }

    private void SetStartupStatus(string message)
    {
        MainThread.BeginInvokeOnMainThread(() => StartupDetail.Text = message);
        StartupDiagnostics.Log(message);
    }
}
