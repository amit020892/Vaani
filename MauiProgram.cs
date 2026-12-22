using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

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
        builder.Services.AddSingleton<ICrashReportService, CrashReportService>();
        builder.Services.AddSingleton<IForegroundListeningService, AndroidForegroundListeningService>();
        var crashReporter = new CrashReportService();
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception ex)
                _ = crashReporter.SaveCrashReportAsync("AppDomain.UnhandledException", ex);
        };
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            _ = crashReporter.SaveCrashReportAsync("TaskScheduler.UnobservedTaskException", args.Exception);
            args.SetObserved();
        };

        return builder.Build();
    }
}
