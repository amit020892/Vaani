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

        // Keep BlazorWebView diagnostics available in Release Android logcat.
        builder.Logging.AddDebug();
        builder.Logging.AddFilter("Microsoft.AspNetCore.Components.WebView", LogLevel.Trace);

        // Register the CommunityToolkit speech implementation and app services.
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
