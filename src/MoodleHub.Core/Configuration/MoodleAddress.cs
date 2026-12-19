using System.Net;
using System.Text.RegularExpressions;

namespace MoodleHub.Core.Configuration
{
    /// <summary>Turns whatever a person copies from the browser into a base URL and a short name.</summary>
    public static class MoodleAddress
    {
        private const string DefaultName = "moodle";

        // First path segments that belong to Moodle itself, so the base URL ends before them
        private static readonly string[] MoodlePaths =
        [
            "admin", "blocks", "calendar", "course", "enrol", "grade", "index.php", "lib", "local", "login", "message",
            "mod", "my", "pluginfile.php", "user", "webservice",
        ];

        // Parts of a host that say nothing about which Moodle it is
        private static readonly string[] GenericLabels = ["www", "moodle", "elearning", "e-learning", "lms"];

        /// <summary>Null when the text is not a web address. Always https, except on this computer.</summary>
        public static string? ToBaseUrl(string text)
        {
            text = text.Trim();
            if (!text.Contains("://"))
                text = "https://" + text;

            if (!Uri.TryCreate(text, UriKind.Absolute, out var uri) || !IsWebAddress(uri))
                return null;

            var scheme = uri.IsLoopback ? uri.Scheme : Uri.UriSchemeHttps;
            var port = uri.IsDefaultPort ? "" : $":{uri.Port}";
            var path = uri.AbsolutePath
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .TakeWhile(x => !MoodlePaths.Contains(x.ToLowerInvariant()))
                .Select(x => "/" + x);

            return $"{scheme}://{uri.Host}{port}{string.Concat(path)}";
        }

        /// <summary>fridle.kst.fri.uniza.sk is fridle, moodle.uniza.sk is uniza; with a number if it is taken.</summary>
        public static string SuggestName(string baseUrl, IEnumerable<string> takenNames)
        {
            var name = GetName(new Uri(baseUrl).Host);
            var candidate = name;
            var number = 2;

            while (takenNames.Contains(candidate, StringComparer.OrdinalIgnoreCase))
                candidate = $"{name}-{number++}";

            return candidate;
        }

        private static bool IsWebAddress(Uri uri)
        {
            var isWeb = uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp;
            var isFullHost = uri.IsLoopback || uri.Host.Contains('.');
            return isWeb && isFullHost && uri.UserInfo == "";
        }

        private static string GetName(string host)
        {
            if (IPAddress.TryParse(host.Trim('[', ']'), out _))
                return DefaultName;

            var label = host.Split('.').FirstOrDefault(x => !GenericLabels.Contains(x)) ?? DefaultName;
            return Regex.Replace(label, "[^A-Za-z0-9_-]", "-");
        }
    }
}
