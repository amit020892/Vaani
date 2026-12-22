using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Media;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Vaani;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        StartupDiagnostics.Log("MauiProgram.CreateMauiApp started.");

        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit();

        builder.Services.AddMauiBlazorWebView();

        // Trace categories are enabled; StartupDiagnostics writes directly to
        // Android logcat so this works without an additional logging provider.
        builder.Logging.AddFilter("Microsoft.AspNetCore.Components.WebView", LogLevel.Trace);

        builder.Services.AddSingleton<ISpeechToText>(SpeechToText.Default);

        builder.Services.AddSingleton<IBatteryOptimizationService, AndroidBatteryOptimizationService>();
        builder.Services.AddSingleton<IContactSearchService, AndroidContactSearchService>();
        builder.Services.AddSingleton<ICrashReportService, CrashReportService>();
        builder.Services.AddSingleton<IDialerService, AndroidDialerService>();
        builder.Services.AddSingleton<IForegroundListeningService, AndroidForegroundListeningService>();
        builder.Services.AddSingleton<INameNormalizer, DevanagariTransliterator>();
        builder.Services.AddSingleton<IVoiceCommandParser, BilingualVoiceCommandParser>();
        builder.Services.AddSingleton<ResilientSpeechService>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        var app = builder.Build();
        StartupDiagnostics.Log("MauiProgram.CreateMauiApp completed.");
        return app;
    }
}
