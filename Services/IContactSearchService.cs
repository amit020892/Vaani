using Vaani.Models;

namespace Vaani.Services;

public interface IContactSearchService
{
    Task<IReadOnlyList<ContactMatch>> SearchAsync(VoiceCommand command, int maxResults = 10);
}
