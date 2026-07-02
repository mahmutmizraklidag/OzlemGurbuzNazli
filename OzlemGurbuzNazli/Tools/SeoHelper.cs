using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using OzlemGurbuzNazli.Models;

namespace OzlemGurbuzNazli.Tools
{
    public static class SeoHelper
    {
        private const string SiteName = "Uzm. Dr. Özlem Gürbüz Nazlı";
        private static readonly Regex HtmlTagRegex = new("<.*?>", RegexOptions.Compiled);
        private static readonly Regex WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);
        private static readonly Regex WordRegex = new(@"[\p{L}\p{N}]{3,}", RegexOptions.Compiled);

        private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
        {
            "bir", "ve", "ile", "icin", "için", "olan", "olarak", "daha", "çok", "cok",
            "gibi", "veya", "ama", "fakat", "hem", "her", "bu", "şu", "su", "o",
            "da", "de", "mi", "mı", "mu", "mü", "en", "iletişim", "iletisim",
            "hakkında", "hakkinda", "sayfa", "sayfası", "sayfasi"
        };

        public static void Apply(
            Controller controller,
            string title,
            string? content = null,
            IEnumerable<string?>? keywordSources = null,
            string? metaTitle = null,
            string? metaDescription = null,
            string? metaKeywords = null)
        {
            var metadata = Generate(title, content, keywordSources, metaTitle, metaDescription, metaKeywords);

            controller.ViewData["Title"] = metadata.Title;
            controller.ViewData["MetaDescription"] = metadata.Description;
            controller.ViewData["MetaKeywords"] = metadata.Keywords;
        }

        public static SeoMetadata Generate(
            string title,
            string? content = null,
            IEnumerable<string?>? keywordSources = null,
            string? metaTitle = null,
            string? metaDescription = null,
            string? metaKeywords = null)
        {
            var cleanTitle = FirstFilled(metaTitle, title, DataRequestModel.SiteSetting.MetaTitle, SiteName);
            var cleanContent = CleanText(content);
            var description = FirstFilled(
                metaDescription,
                Truncate(cleanContent, 155),
                DataRequestModel.SiteSetting.MetaDescription,
                $"{cleanTitle} hakkında bilgi almak ve randevu oluşturmak için {SiteName} ile iletişime geçin.");

            var keywords = FirstFilled(
                metaKeywords,
                BuildKeywords(keywordSources ?? new[] { title, cleanContent }),
                DataRequestModel.SiteSetting.Keywords,
                $"{title}, {SiteName}");

            return new SeoMetadata(cleanTitle, description, keywords);
        }

        public static string CleanText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            var withoutTags = HtmlTagRegex.Replace(value, " ");
            var decoded = WebUtility.HtmlDecode(withoutTags);
            return WhitespaceRegex.Replace(decoded, " ").Trim();
        }

        private static string BuildKeywords(IEnumerable<string?> sources)
        {
            var frequencies = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var source in sources)
            {
                foreach (Match match in WordRegex.Matches(CleanText(source)))
                {
                    var word = match.Value.Trim().Trim(',', '.', ':', ';', '!', '?', '"', '\'');
                    if (word.Length < 3 || StopWords.Contains(word))
                    {
                        continue;
                    }

                    frequencies[word] = frequencies.TryGetValue(word, out var count) ? count + 1 : 1;
                }
            }

            return string.Join(", ", frequencies
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .Take(10)
                .Select(x => x.Key));
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length <= maxLength)
            {
                return value;
            }

            var trimmed = value[..maxLength].Trim();
            var lastSpace = trimmed.LastIndexOf(' ');

            return (lastSpace > 80 ? trimmed[..lastSpace] : trimmed).TrimEnd('.', ',', ';', ':') + "...";
        }

        private static string FirstFilled(params string?[] values)
        {
            return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim() ?? string.Empty;
        }
    }

    public sealed record SeoMetadata(string Title, string Description, string Keywords);
}
