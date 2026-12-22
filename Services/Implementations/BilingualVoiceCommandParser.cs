using System.Text.RegularExpressions;
using Vaani.Models;

namespace Vaani.Services;

public sealed class BilingualVoiceCommandParser : IVoiceCommandParser
{
    private static readonly Regex CommandWordsRegex = new(
        @"\b(call|dial|phone|ring|recent|history|last|to|number|please|कॉल|फ़ोन|फोन|लगाओ|करो|मिलाओ|को|नंबर|हाल|आखिरी)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public VoiceCommand Parse(string transcript, string culture)
    {
        if (string.IsNullOrWhiteSpace(transcript))
            return new VoiceCommand(transcript ?? "", "", culture, CommandAction.Unknown);

        bool wantsRecent =
            transcript.Contains("recent", StringComparison.OrdinalIgnoreCase) ||
            transcript.Contains("history", StringComparison.OrdinalIgnoreCase) ||
            transcript.Contains("last", StringComparison.OrdinalIgnoreCase) ||
            transcript.Contains("हाल", StringComparison.OrdinalIgnoreCase) ||
            transcript.Contains("आखिरी", StringComparison.OrdinalIgnoreCase);

        string cleaned = CommandWordsRegex.Replace(transcript, "").Trim();
        var action = wantsRecent ? CommandAction.DialRecentCall : CommandAction.DialContact;

        return new VoiceCommand(transcript.Trim(), cleaned, culture, action);
    }
}
