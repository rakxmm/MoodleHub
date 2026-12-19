using System.Diagnostics;

namespace MoodleHub.Desktop.Services
{
    public static class Browser
    {
        public static void Open(string? url)
        {
            // Shell execute would also start programs and custom protocols
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
                Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
    }
}
