using System.Text;

namespace Vaani.Services;

public sealed class DevanagariTransliterator : INameNormalizer
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['अ'] = "a", ['आ'] = "aa", ['इ'] = "i", ['ई'] = "ee", ['उ'] = "u", ['ऊ'] = "uu",
        ['ए'] = "e", ['ऐ'] = "ai", ['ओ'] = "o", ['औ'] = "au",
        ['क'] = "k", ['ख'] = "kh", ['ग'] = "g", ['घ'] = "gh", ['च'] = "ch", ['छ'] = "chh",
        ['ज'] = "j", ['झ'] = "jh", ['ट'] = "t", ['ठ'] = "th", ['ड'] = "d", ['ढ'] = "dh",
        ['त'] = "t", ['थ'] = "th", ['द'] = "d", ['ध'] = "dh", ['न'] = "n",
        ['प'] = "p", ['फ'] = "ph", ['ब'] = "b", ['भ'] = "bh", ['म'] = "m",
        ['य'] = "y", ['र'] = "r", ['ल'] = "l", ['व'] = "v", ['श'] = "sh", ['ष'] = "sh",
        ['स'] = "s", ['ह'] = "h", ['ा'] = "a", ['ि'] = "i", ['ी'] = "ee", ['ु'] = "u",
        ['ू'] = "uu", ['े'] = "e", ['ै'] = "ai", ['ो'] = "o", ['ौ'] = "au", ['ं'] = "n", ['्'] = ""
    };

    public string NormalizeForSearch(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;

        var sb = new StringBuilder(input.Length);
        foreach (char ch in input.ToLowerInvariant())
        {
            sb.Append(Map.TryGetValue(ch, out var mapped) ? mapped : ch);
        }
        return sb.ToString().Trim();
    }
}
