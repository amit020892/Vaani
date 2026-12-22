using System.Globalization;
using CommunityToolkit.Maui.Media;

namespace Vaani.Services;

public sealed class ResilientSpeechService
{
    private readonly ISpeechToText _speechToText;
    private readonly IBatteryOptimizationService _batteryService;

    public ResilientSpeechService(
        ISpeechToText speechToText,
        IBatteryOptimizationService batteryService)
    {
        _speechToText = speechToText;
        _batteryService = batteryService;
    }

    public async Task<(bool Ok, string Message)> ListenWithRetryAsync(
        string culture,
        Action<string> onPartial,
        CancellationToken cancellationToken,
        int maxRetries = 2)
    {
        var granted = await _speechToText.RequestPermissions(cancellationToken);
        if (!granted)
            return (false, "Speech recognition permission denied.");

        EventHandler<SpeechToTextRecognitionResultUpdatedEventArgs>? updatedHandler = null;
        updatedHandler = (_, args) => onPartial(args.RecognitionResult);
        _speechToText.RecognitionResultUpdated += updatedHandler;

        try
        {
            Exception? lastError = null;
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    await _speechToText.StartListenAsync(new SpeechToTextOptions
                    {
                        Culture = CultureInfo.GetCultureInfo(culture),
                        ShouldReportPartialResults = true
                    }, cancellationToken);

                    return (true, "Listening...");
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    if (attempt < maxRetries)
                        await Task.Delay(TimeSpan.FromMilliseconds(350 * attempt), cancellationToken);
                }
            }

            var hint = _batteryService.IsIgnoringBatteryOptimizations()
                ? "Speech service unavailable. Check Google/speech app battery settings."
                : "Speech service interrupted by battery optimization. Tap 'Fix Battery Optimization'.";
            return (false, $"{hint} ({lastError?.Message})");
        }
        finally
        {
            _speechToText.RecognitionResultUpdated -= updatedHandler;
        }
    }
}
