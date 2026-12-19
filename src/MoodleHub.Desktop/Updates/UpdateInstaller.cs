using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace MoodleHub.Desktop.Updates
{
    /// <summary>
    /// A running program cannot overwrite itself, so the new version does it: the old one starts it and ends,
    /// the new one copies itself over the old file and starts it from there.
    /// </summary>
    public static class UpdateInstaller
    {
        private const string InstallArgument = "--install-update";
        private const string FinishedArgument = "--update-finished";
        private const int MaxAttempts = 40;

        private static readonly TimeSpan Pause = TimeSpan.FromMilliseconds(250);

        /// <summary>This process was started only to install itself.</summary>
        public static bool IsInstalling(string[] args)
            => args.Length >= 2 && args[0] == InstallArgument;

        /// <summary>Right after an installation, so a failed one is not repeated forever.</summary>
        public static bool IsFinished(string[] args)
            => args.Contains(FinishedArgument);

        /// <summary>False when the new version could not be started, the old one then simply goes on.</summary>
        public static bool TryStart(string newProgram, InstalledApp app, string[] args)
        {
            try
            {
                Process.Start(newProgram, [InstallArgument, app.Path, .. args]);
                return true;
            }
            catch (Win32Exception)
            {
                return false;
            }
        }

        public static async Task InstallAsync(string[] args)
        {
            var target = args[1];
            await ReplaceAsync(Environment.ProcessPath!, target);

            // Also after a failure: the old version is still there and works
            Process.Start(target, [.. args.Skip(2), FinishedArgument]);
        }

        /// <summary>Waits until the old program ends. False when its file stays in use.</summary>
        public static async Task<bool> ReplaceAsync(string newProgram, string target)
        {
            // Copied next to the target first, so the target is always a complete program
            var copy = target + ".new";
            for (var attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                try
                {
                    File.Copy(newProgram, copy, overwrite: true);
                    File.Move(copy, target, overwrite: true);
                    return true;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    await Task.Delay(Pause);
                }
            }

            File.Delete(copy);
            return false;
        }
    }
}
