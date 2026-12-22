#if ANDROID
using Android.Database;
using Android.Provider;
#endif
using Vaani.Models;

namespace Vaani.Services;

public sealed class AndroidContactSearchService : IContactSearchService
{
    private readonly INameNormalizer _normalizer;

    public AndroidContactSearchService(INameNormalizer normalizer) => _normalizer = normalizer;

    public async Task<IReadOnlyList<ContactMatch>> SearchAsync(VoiceCommand command, int maxResults = 10)
    {
        var query = command.NormalizedQuery;
        var transliterated = _normalizer.NormalizeForSearch(query);

        var recent = await QueryRecentCallsAsync(query, transliterated, maxResults);
        if (command.Action == CommandAction.DialRecentCall)
            return recent;

        var contacts = await QueryContactsAsync(query, transliterated, maxResults);
        return contacts.Count > 0 ? contacts : recent;
    }

    private static Task<List<ContactMatch>> QueryContactsAsync(string rawQuery, string normalizedQuery, int maxResults)
    {
        var results = new List<ContactMatch>();
        if (string.IsNullOrWhiteSpace(rawQuery)) return Task.FromResult(results);

#if ANDROID
        var uri = ContactsContract.CommonDataKinds.Phone.ContentUri;
        if (uri is null) return Task.FromResult(results);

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
                string name = nameIdx >= 0 ? cursor.GetString(nameIdx) ?? "" : "";
                string number = numIdx >= 0 ? cursor.GetString(numIdx) ?? "" : "";
                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(number)) continue;

                int score = ScoreMatch(name, rawQuery, normalizedQuery);
                if (score > 0)
                    results.Add(new ContactMatch(name, number, "Contact", score));
            } while (cursor.MoveToNext());
        }
#endif
        return Task.FromResult(results.OrderByDescending(m => m.Score).Take(maxResults).ToList());
    }

    private static Task<List<ContactMatch>> QueryRecentCallsAsync(string rawQuery, string normalizedQuery, int maxResults)
    {
        var results = new List<ContactMatch>();
#if ANDROID
        var uri = CallLog.Calls.ContentUri;
        if (uri is null) return Task.FromResult(results);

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
                string number = numIdx >= 0 ? cursor.GetString(numIdx) ?? "" : "";
                if (string.IsNullOrWhiteSpace(number)) continue;

                int score = string.IsNullOrWhiteSpace(rawQuery) ? 50 : ScoreMatch(name, rawQuery, normalizedQuery);
                if (score > 0 || number.Contains(rawQuery, StringComparison.OrdinalIgnoreCase))
                    results.Add(new ContactMatch(name, number, "Recent Call", score));
            } while (cursor.MoveToNext() && results.Count < maxResults * 2);
        }
#endif
        return Task.FromResult(results.OrderByDescending(m => m.Score).Take(maxResults).ToList());
    }

    private static int ScoreMatch(string candidate, string rawQuery, string normalizedQuery)
    {
        if (candidate.Equals(rawQuery, StringComparison.OrdinalIgnoreCase)) return 100;
        if (candidate.Contains(rawQuery, StringComparison.OrdinalIgnoreCase)) return 80;
        if (!string.IsNullOrWhiteSpace(normalizedQuery) &&
            candidate.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)) return 60;
        return 0;
    }
}
