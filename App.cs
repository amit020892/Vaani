using Microsoft.AspNetCore.Components.WebView.Maui;
using Vaani.Components.Pages;

namespace Vaani;

public sealed class App : Microsoft.Maui.Controls.Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var webView = new BlazorWebView
        {
            HostPage = "wwwroot/index.html"
        };
        webView.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(Home)
        });

        var page = new ContentPage
        {
            Content = webView
        };

        return new Window(page);
    }
}
