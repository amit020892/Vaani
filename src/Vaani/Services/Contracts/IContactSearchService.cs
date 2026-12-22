namespace Vaani.Services;

public interface IContactSearchService
{
    Task<ContactSearchResult> SearchAsync(
        string query,
        int maxResults = 20,
        CancellationToken cancellationToken = default);
}
