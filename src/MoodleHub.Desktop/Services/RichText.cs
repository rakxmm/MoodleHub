using System.Net;
using System.Text.RegularExpressions;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Longer texts from Moodle: paragraphs and links, no other formatting.</summary>
    public static class RichText
    {
        private const string Anchor = @"<a\b[^>]*?href\s*=\s*[""'](https?://[^""']+)[""'][^>]*>(.*?)</a>";

        // Characters no text uses. They mark a link while the HTML turns into lines.
        private const string Markers = "[\uE000-\uE002]";
        private const string MarkedLink = "\uE000(\\d+)\uE001(.*?)\uE002";

        private const string Address = @"https?://[^\s<>""\uE000-\uE002]*[^\s<>""\uE000-\uE002.,;:!?)]";

        public static IReadOnlyList<TextPart> FromHtml(string? html)
        {
            var urls = new List<string>();
            var marked = Regex.Replace(Regex.Replace(html ?? "", Markers, ""), Anchor, x =>
            {
                urls.Add(WebUtility.HtmlDecode(x.Groups[1].Value));
                return $"\uE000{urls.Count - 1}\uE001{x.Groups[2].Value}\uE002";
            }, RegexOptions.IgnoreCase | RegexOptions.Singleline);

            var text = Text.Paragraphs(marked);
            var parts = new List<TextPart>();
            var position = 0;

            foreach (Match link in Regex.Matches(text, $"{MarkedLink}|{Address}", RegexOptions.Singleline))
            {
                AddText(parts, text[position..link.Index]);
                parts.Add(ToLink(link, urls));
                position = link.Index + link.Length;
            }
            AddText(parts, text[position..]);
            return parts;
        }

        private static void AddText(List<TextPart> parts, string text)
        {
            if (text != "")
                parts.Add(new TextPart(text));
        }

        private static TextPart ToLink(Match link, IReadOnlyList<string> urls)
        {
            if (!link.Groups[1].Success)
                return new TextPart(link.Value, link.Value);

            // A picture can be a link too, then there is no text
            var url = urls[int.Parse(link.Groups[1].Value)];
            var text = link.Groups[2].Value.Trim();
            return new TextPart(text == "" ? url : text, url);
        }
    }
}
