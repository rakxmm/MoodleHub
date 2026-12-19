using System.IO;
using System.Runtime.InteropServices;

namespace MoodleHub.Desktop.Services
{
    public static class DownloadDirectory
    {
        private static Guid _downloadsId = new("374DE290-123F-4565-9164-39C4925E467B");

        /// <param name="configured">Null or empty for MoodleHub in the user's Downloads.</param>
        public static string Resolve(string? configured)
        {
            if (!string.IsNullOrEmpty(configured))
                return Path.GetFullPath(configured);

            // The user may have moved Downloads somewhere else, only Windows knows where
            SHGetKnownFolderPath(ref _downloadsId, 0, 0, out var downloads);
            downloads ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            return Path.Combine(downloads, "MoodleHub");
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHGetKnownFolderPath(
            ref Guid folder, uint flags, nint token, [MarshalAs(UnmanagedType.LPWStr)] out string? path);
    }
}
