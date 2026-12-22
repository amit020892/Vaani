using System.Text;

namespace Vaani.Services;

/// <summary>
/// Produces a comparison-friendly Latin representation of Devanagari names.
/// This is intentionally a search normalizer, not a scholarly transliteration.
/// </summary>
public sealed class DevanagariTransliterator : INameNormalizer
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['अ'] = "a", ['आ'] = "aa", ['इ'] = "i", ['ई'] = "ee",
        ['उ'] = "u", ['ऊ'] = "uu", ['ऋ'] = "ri", ['ए'] = "e",
        ['ऐ'] = "ai", ['ओ'] = "o", ['औ'] = "au",
        ['क'] = "k", ['ख'] = "kh", ['ग'] = "g", ['घ'] = "gh", ['ङ'] = "n",
        ['च'] = "ch", ['छ'] = "chh", ['ज'] = "j", ['झ'] = "jh", ['ञ'] = "ny",
        ['ट'] = "t", ['ठ'] = "th", ['ड'] = "d", ['ढ'] = "dh", ['ण'] = "n",
        ['त'] = "t", ['थ'] = "th", ['द'] = "d", ['ध'] = "dh", ['न'] = "n",
        ['प'] = "p", ['फ'] = "ph", ['ब'] = "b", ['भ'] = "bh", ['म'] = "m",
        ['य'] = "y", ['र'] = "r", ['ल'] = "l", ['ळ'] = "l", ['व'] = "v",
        ['श'] = "sh", ['ष'] = "sh", ['स'] = "s", ['ह'] = "h",
        ['क़'] = "q", ['ख़'] = "kh", ['ग़'] = "gh", ['ज़'] = "z",
        ['ड़'] = "d", ['ढ़'] = "dh", ['फ़'] = "f", ['य़'] = "y",
        ['ा'] = "a", ['ि'] = "i", ['ी'] = "ee", ['ु'] = "u",
        ['ू'] = "uu", ['ृ'] = "ri", ['े'] = "e", ['ै'] = "ai",
        ['ो'] = "o", ['ौ'] = "au", ['ं'] = "n", ['ँ'] = "n",
        ['ः'] = "h", ['्'] = "", ['़'] = ""
    };

    public string NormalizeForSearch(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return string.Empty;

        var output = new StringBuilder(input.Length * 2);
        foreach (var rune in input.Trim().ToLowerInvariant().EnumerateRunes())
        {
            if (rune.IsAscii)
            {
                var ch = (char)rune.Value;
                if (char.IsLetterOrDigit(ch))
                    output.Append(ch);
                continue;
            }

            if (rune.Value <= char.MaxValue && Map.TryGetValue((char)rune.Value, out var mapped))
            {
                output.Append(mapped);
                continue;
            }

            // Ignore Devanagari combining marks not needed for matching; retain
            // other scripts/letters so mixed-script names remain searchable.
            var category = Rune.GetUnicodeCategory(rune);
            if (category is UnicodeCategory.NonSpacingMark or
                UnicodeCategory.SpacingCombiningMark or
                UnicodeCategory.EnclosingMark)
                continue;

            if (Rune.IsLetterOrDigit(rune))
                output.Append(rune.ToString());
        }

        return output.ToString();
    }
}
