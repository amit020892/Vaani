namespace Vaani.Services;

public sealed class AndroidContactSearchService : IContactSearchService
{
    private const int MaximumRowsToRead = 3000;
    private readonly INameNormalizer _normalizer;

    public AndroidContactSearchService(INameNormalizer normalizer) => _normalizer = normalizer;

    public async Task<ContactSearchResult> SearchAsync(
        string query,
        int maxResults = 20,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new(ContactSearchStatus.InvalidQuery, Array.Empty<ContactPerson>(), "Enter a name to search.");

        var normalizedQuery = _normalizer.NormalizeForSearch(query);
        if (string.IsNullOrWhiteSpace(normalizedQuery))
            return new(ContactSearchStatus.InvalidQuery, Array.Empty<ContactPerson>(), "Enter a name to search.");

#if ANDROID
        try
        {
            var permission = await Permissions.RequestAsync<Permissions.ContactsRead>();
            if (permission != PermissionStatus.Granted)
                return new(ContactSearchStatus.PermissionDenied, Array.Empty<ContactPerson>(),
                    "Contacts permission was not granted. You can still try a phone number in your system dialer.");

            cancellationToken.ThrowIfCancellationRequested();
            var uri = ContactsContract.CommonDataKinds.Phone.ContentUri;
            if (uri is null)
                return new(ContactSearchStatus.ProviderUnavailable, Array.Empty<ContactPerson>(),
                    "The Android contacts provider is unavailable.");

            string[] projection =
            {
                ContactsContract.CommonDataKinds.Phone.InterfaceConsts.ContactId,
                ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName,
                ContactsContract.CommonDataKinds.Phone.InterfaceConsts.Number
            };

            using ICursor? cursor = Platform.AppContext.ContentResolver?.Query(
                uri, projection, null, null,
                $"{ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName} ASC");

            if (cursor is null)
                return new(ContactSearchStatus.ProviderUnavailable, Array.Empty<ContactPerson>(),
                    "Android could not open the contacts provider.");

            var grouped = new Dictionary<string, (string Name, int Score, List<ContactPhoneNumber> Numbers)>();
            int idIndex = cursor.GetColumnIndex(projection[0]);
            int nameIndex = cursor.GetColumnIndex(projection[1]);
            int numberIndex = cursor.GetColumnIndex(projection[2]);
            int rowsRead = 0;

            while (cursor.MoveToNext() && rowsRead++ < MaximumRowsToRead)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string contactId = idIndex >= 0 ? cursor.GetString(idIndex) ?? string.Empty : string.Empty;
                string name = nameIndex >= 0 ? cursor.GetString(nameIndex) ?? string.Empty : string.Empty;
                string number = numberIndex >= 0 ? cursor.GetString(numberIndex) ?? string.Empty : string.Empty;
                if (string.IsNullOrWhiteSpace(contactId) ||
                    string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(number))
                    continue;

                int score = ScoreMatch(name, query, normalizedQuery);
                if (score == 0)
                    continue;

                if (!grouped.TryGetValue(contactId, out var person))
                    person = (name, score, new List<ContactPhoneNumber>());

                string numberKey = NormalizeNumber(number);
                if (!person.Numbers.Any(x => NormalizeNumber(x.Number) == numberKey))
                    person.Numbers.Add(new ContactPhoneNumber(number, "Saved number"));

                grouped[contactId] = (person.Name, Math.Max(person.Score, score), person.Numbers);
            }

            var people = grouped
                .Select(x => new ContactPerson(x.Key, x.Value.Name,
                    x.Value.Numbers.AsReadOnly(), x.Value.Score))
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
                .Take(Math.Clamp(maxResults, 1, 50))
                .ToArray();

            return people.Length == 0
                ? new(ContactSearchStatus.NoMatches, people, "No matching contact was found.")
                : new(ContactSearchStatus.Success, people);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Contact search provider error: {ex.GetType().Name}");
            return new(ContactSearchStatus.Failure, Array.Empty<ContactPerson>(),
                "Contact search failed. Please try again.");
        }
#else
        await Task.CompletedTask;
        return new(ContactSearchStatus.ProviderUnavailable, Array.Empty<ContactPerson>(),
            "Contact search is available on Android devices.");
#endif
    }

    private int ScoreMatch(string candidate, string rawQuery, string normalizedQuery)
    {
        if (candidate.Equals(rawQuery, StringComparison.OrdinalIgnoreCase))
            return 100;

        if (candidate.Contains(rawQuery, StringComparison.OrdinalIgnoreCase))
            return 80;

        var normalizedCandidate = _normalizer.NormalizeForSearch(candidate);
        if (normalizedCandidate.Equals(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            return 95;

        if (normalizedCandidate.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            return 70;

        var queryTokens = normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var candidateTokens = normalizedCandidate.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (queryTokens.Length > 0 && queryTokens.All(q =>
                candidateTokens.Any(c => c.StartsWith(q, StringComparison.OrdinalIgnoreCase))))
            return 60;

        return 0;
    }

    private static string NormalizeNumber(string number) =>
        new(number.Where(char.IsDigit).ToArray());
}
