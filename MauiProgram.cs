using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Media;
using Microsoft.Extensions.Logging;
using Vaani.Services;

namespace Vaani;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddMauiBlazorWebView();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<ISpeechToText>(SpeechToText.Default);
        builder.Services.AddSingleton<IBatteryOptimizationService, AndroidBatteryOptimizationService>();
        builder.Services.AddSingleton<ResilientSpeechService>();
        builder.Services.AddSingleton<INameNormalizer, DevanagariTransliterator>();
        builder.Services.AddSingleton<IVoiceCommandParser, BilingualVoiceCommandParser>();
        builder.Services.AddSingleton<IContactSearchService, AndroidContactSearchService>();
        builder.Services.AddSingleton<IDialerService, AndroidDialerService>();
builder.Services.AddSingleton<IForegroundListeningService, AndroidForegroundListeningService>();
        return builder.Build();
    }
}
