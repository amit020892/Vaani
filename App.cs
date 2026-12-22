using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Vaani;

public sealed class App : MauiApplication
{
    protected override MauiWindow CreateWindow(IActivationState? activationState)
    {
        var page = new MauiContentPage
        {
            Title = "Vaani",
            BackgroundColor = MauiColor.FromArgb("#1E3A8A"),
            Content = new VerticalStackLayout
            {
                Spacing = 16,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Padding = new Thickness(24),
                Children =
                {
                    new MauiLabel
                    {
                        Text = "Vaani Smoke Test OK",
                        TextColor = Colors.White,
                        FontSize = 28,
                        FontAttributes = FontAttributes.Bold,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new MauiLabel
                    {
                        Text = ".NET 10 MAUI Android UI rendered successfully.",
                        TextColor = MauiColor.FromArgb("#DBEAFE"),
                        FontSize = 16,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new MauiButton
                    {
                        Text = "Tap to verify UI thread",
                        BackgroundColor = Colors.White,
                        TextColor = MauiColor.FromArgb("#1E3A8A"),
                        CornerRadius = 8,
                        Padding = new Thickness(20, 12)
                    }
                }
            }
        };

        return new MauiWindow(page);
    }
}