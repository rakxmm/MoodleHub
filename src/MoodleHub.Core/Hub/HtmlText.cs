using System.Net;

namespace MoodleHub.Core.Hub
{
    internal static class HtmlText
    {
        // Moodle returns names as HTML, e.g. "Algorithms &amp; data"
        public static string Decode(string html)
            => WebUtility.HtmlDecode(html);

        /// <summary>Plain text written by the user, so that Moodle shows it exactly as it was written.</summary>
        public static string Encode(string text)
            => text.Trim()
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .ReplaceLineEndings("<br />");
    }
}
