using System.Diagnostics;
using System.IO;
using System.Reflection;
using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Updates
{
    /// <summary>The running program.</summary>
    public record InstalledApp(string Path, Version Version)
    {
        public static InstalledApp Current { get; } =
            new InstalledApp(Environment.ProcessPath!, Assembly.GetExecutingAssembly().GetName().Version!);

        public string VersionText => Strings.Current.Version(Version.ToString(3));

        /// <summary>Only the single released file can be replaced, not a build with libraries next to it.</summary>
        public bool CanBeUpdated => !File.Exists(System.IO.Path.ChangeExtension(Path, ".dll")) && IsFolderWritable();

        /// <summary>The file cannot be replaced while another window of the app is open.</summary>
        public static bool IsRunningTwice()
            => Process.GetProcessesByName(Process.GetCurrentProcess().ProcessName).Length > 1;

        private bool IsFolderWritable()
        {
            try
            {
                var probe = Path + ".probe";
                File.Create(probe, bufferSize: 1, FileOptions.DeleteOnClose).Dispose();
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
