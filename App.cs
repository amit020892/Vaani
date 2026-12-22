using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Vaani;

public sealed class App : Application
{
    public App()
    {
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var page = new ContentPage
        {
            Title = "Vaani",
            BackgroundColor = Color.FromArgb("#1E3A8A"), // Bright Navy Blue so it's unmistakably not a black screen
            Content = new VerticalStackLayout
            {
                Spacing = 16,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Padding = new Thickness(24),
                Children =
                {
                    new Label
                    {
                        Text = "Vaani Smoke Test OK",
                        TextColor = Colors.White,
                        FontSize = 28,
                        FontAttributes = FontAttributes.Bold,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Label
                    {
                        Text = ".NET 10 MAUI Android UI rendered successfully.",
                        TextColor = Color.FromArgb("#DBEAFE"),
                        FontSize = 16,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Button
                    {
                        Text = "Tap to verify UI thread",
                        BackgroundColor = Colors.White,
                        TextColor = Color.FromArgb("#1E3A8A"),
                        CornerRadius = 8,
                        Padding = new Thickness(20, 12)
                    }
                }
            }
        };

        return new Window(page);
    }
}
