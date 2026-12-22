using Vaani.Models;

namespace Vaani.Services;

public interface IVoiceCommandParser
{
    VoiceCommand Parse(string transcript, string culture);
}
