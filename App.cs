namespace Vaani;

public sealed class App : Microsoft.Maui.Controls.Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var page = new ContentPage
        {
            BackgroundColor = Color.FromArgb("#0F172A"),
            Content = new VerticalStackLayout
            {
                Spacing = 12,
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Padding = new Thickness(24),
                Children =
                {
                    new Label
                    {
                        Text = "Vaani Smoke Test OK",
                        TextColor = Colors.White,
                        FontSize = 26,
                        FontAttributes = FontAttributes.Bold,
                        HorizontalTextAlignment = TextAlignment.Center
                    },
                    new Label
                    {
                        Text = "Core MAUI Android launch succeeded.",
                        TextColor = Color.FromArgb("#94A3B8"),
                        FontSize = 15,
                        HorizontalTextAlignment = TextAlignment.Center
                    }
                }
            }
        };

        return new Window(page);
    }
}
