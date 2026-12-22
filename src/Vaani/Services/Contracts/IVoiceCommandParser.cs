
namespace Vaani.Services;

public interface IVoiceCommandParser
{
    VoiceCommand Parse(string transcript, string culture);
}
