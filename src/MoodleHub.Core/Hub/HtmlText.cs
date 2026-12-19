using System.Net;

namespace MoodleHub.Core.Hub
{
    internal static class HtmlText
    {
        // Moodle returns names as HTML, e.g. "Algorithms &amp; data"
        public static string Decode(string html)
            => WebUtility.HtmlDecode(html);
    }
}
