namespace Vaani.Models;

public enum CommandAction
{
    Unknown,
    DialContact,
    DialRecentCall
}

public sealed record VoiceCommand(
    string RawTranscript,
    string NormalizedQuery,
    string Culture,
    CommandAction Action);
