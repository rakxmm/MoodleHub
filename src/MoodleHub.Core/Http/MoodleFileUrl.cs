using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;

namespace MoodleHub.Core.Http
{
    /// <summary>
    /// Adds the token to file URLs. This is the only place a token goes into a URL, so it only accepts
    /// the file script of the instance itself. Another path on the same host may be a different application.
    /// </summary>
    public static class MoodleFileUrl
    {
        private const string FileScript = "webservice/pluginfile.php";
        private const string BrowserFileScript = "pluginfile.php";

        public static Uri WithToken(MoodleInstance instance, string fileUrl, string token)
        {
            if (!Uri.TryCreate(fileUrl, UriKind.Absolute, out var url)
                || !IsSameServer(instance.BaseUri, url)
                || !IsFileScript(instance.BaseUri, url))
            {
                throw new MoodleFileUrlException(
                    $"The URL is not a file of Moodle instance '{instance.Name}'. Expected {instance.BaseUri}{FileScript}/...");
            }

            var separator = url.Query == "" ? "?" : "&";
            return new Uri($"{url.GetLeftPart(UriPartial.Query)}{separator}token={Uri.EscapeDataString(token)}");
        }

        /// <summary>The same file for the web service. An address of something else stays as it is.</summary>
        public static string? FromBrowserUrl(MoodleInstance instance, string? url)
        {
            var script = instance.BaseUri + BrowserFileScript;
            return url != null && url.StartsWith(script, StringComparison.Ordinal)
                ? instance.BaseUri + FileScript + url[script.Length..]
                : url;
        }

        private static bool IsSameServer(Uri baseUri, Uri url)
            => url.Scheme == baseUri.Scheme
                && url.IdnHost.Equals(baseUri.IdnHost, StringComparison.OrdinalIgnoreCase)
                && url.Port == baseUri.Port
                && url.UserInfo == "";

        private static bool IsFileScript(Uri baseUri, Uri url)
        {
            // Uri resolves plain "..", this catches encoded variants a server might still resolve
            if (Uri.UnescapeDataString(url.AbsolutePath).Split('/', '\\').Contains(".."))
                return false;

            // Without slash arguments Moodle uses pluginfile.php?file=/... instead of pluginfile.php/...
            var script = baseUri.AbsolutePath + FileScript;
            return url.AbsolutePath == script || url.AbsolutePath.StartsWith(script + "/", StringComparison.Ordinal);
        }
    }
}
