namespace Vaani.Services;

public sealed class AndroidContactSearchService : IContactSearchService
{
    private readonly INameNormalizer _normalizer;

    public AndroidContactSearchService(INameNormalizer normalizer) => _normalizer = normalizer;

    public async Task<IReadOnlyList<ContactMatch>> SearchAsync(VoiceCommand command, int maxResults = 10)
    {
        var query = command.NormalizedQuery?.Trim() ?? string.Empty;
        var normalizedQuery = _normalizer.NormalizeForSearch(query);

        // Do not touch the sensitive call-log provider for an ordinary contact
        // request. Ask for its permission only for an explicit recent-call action.
        if (command.Action == CommandAction.DialRecentCall)
        {
#if ANDROID
            var permission = await Permissions.RequestAsync<CallLogPermission>();
            if (permission != PermissionStatus.Granted)
                return Array.Empty<ContactMatch>();
#endif
            return await QueryRecentCallsAsync(query, normalizedQuery, maxResults);
        }

        return await QueryContactsAsync(query, normalizedQuery, maxResults);
    }

    private Task<List<ContactMatch>> QueryContactsAsync(string rawQuery, string normalizedQuery, int maxResults)
    {
        var results = new List<ContactMatch>();
        if (string.IsNullOrWhiteSpace(rawQuery))
            return Task.FromResult(results);

#if ANDROID
        try
        {
            var uri = ContactsContract.CommonDataKinds.Phone.ContentUri;
            if (uri is null)
                return Task.FromResult(results);

            string[] projection =
            {
                ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName,
                ContactsContract.CommonDataKinds.Phone.Number
            };

            using ICursor? cursor = Platform.AppContext.ContentResolver?.Query(
                uri, projection, null, null,
                $"{ContactsContract.CommonDataKinds.Phone.InterfaceConsts.DisplayName} ASC");

            if (cursor is not null && cursor.MoveToFirst())
            {
                int nameIdx = cursor.GetColumnIndex(projection[0]);
                int numIdx = cursor.GetColumnIndex(projection[1]);

                do
                {
                    string name = nameIdx >= 0 ? cursor.GetString(nameIdx) ?? string.Empty : string.Empty;
                    string number = numIdx >= 0 ? cursor.GetString(numIdx) ?? string.Empty : string.Empty;
                    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(number))
                        continue;

                    int score = ScoreMatch(name, rawQuery, normalizedQuery);
                    if (score > 0)
                        results.Add(new ContactMatch(name, number, "Contact", score));
                } while (cursor.MoveToNext());
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Contact search failed: {ex}");
        }
#endif
        return Task.FromResult(results.OrderByDescending(m => m.Score).Take(maxResults).ToList());
    }

    private Task<List<ContactMatch>> QueryRecentCallsAsync(string rawQuery, string normalizedQuery, int maxResults)
    {
        var results = new List<ContactMatch>();
#if ANDROID
        try
        {
            var uri = CallLog.Calls.ContentUri;
            if (uri is null)
                return Task.FromResult(results);

            string[] projection = { CallLog.Calls.CachedName, CallLog.Calls.Number, CallLog.Calls.Date };
            using ICursor? cursor = Platform.AppContext.ContentResolver?.Query(
                uri, projection, null, null, $"{CallLog.Calls.Date} DESC");

            if (cursor is not null && cursor.MoveToFirst())
            {
                int nameIdx = cursor.GetColumnIndex(projection[0]);
                int numIdx = cursor.GetColumnIndex(projection[1]);

                do
                {
                    string name = nameIdx >= 0 ? cursor.GetString(nameIdx) ?? "Unknown" : "Unknown";
                    string number = numIdx >= 0 ? cursor.GetString(numIdx) ?? string.Empty : string.Empty;
                    if (string.IsNullOrWhiteSpace(number))
                        continue;

                    int score = string.IsNullOrWhiteSpace(rawQuery) ? 50 : ScoreMatch(name, rawQuery, normalizedQuery);
                    if (score > 0 || (!string.IsNullOrWhiteSpace(rawQuery) &&
                                      number.Contains(rawQuery, StringComparison.OrdinalIgnoreCase)))
                        results.Add(new ContactMatch(name, number, "Recent Call", score));
                } while (cursor.MoveToNext() && results.Count < maxResults * 2);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Recent-call search failed: {ex}");
        }
#endif
        return Task.FromResult(results.OrderByDescending(m => m.Score).Take(maxResults).ToList());
    }

#if ANDROID
    private sealed class CallLogPermission : Permissions.BasePlatformPermission
    {
        public override (string androidPermission, bool isRuntime)[] RequiredPermissions =>
            new[] { (Android.Manifest.Permission.ReadCallLog, true) };
    }
#endif

    private int ScoreMatch(string candidate, string rawQuery, string normalizedQuery)
    {
        if (candidate.Equals(rawQuery, StringComparison.OrdinalIgnoreCase))
            return 100;

        if (candidate.Contains(rawQuery, StringComparison.OrdinalIgnoreCase))
            return 80;

        var normalizedCandidate = _normalizer.NormalizeForSearch(candidate);
        if (!string.IsNullOrWhiteSpace(normalizedQuery) &&
            normalizedCandidate.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            return 70;

        if (!string.IsNullOrWhiteSpace(normalizedQuery) &&
            candidate.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            return 60;

        return 0;
    }
}
