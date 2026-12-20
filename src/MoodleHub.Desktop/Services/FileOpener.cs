using System.Diagnostics;
using System.IO;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Saves course files to one folder and opens them. Never overwrites a file.</summary>
    public class FileOpener
    {
        private readonly MoodleHubService _hub;
        private readonly string _downloadDirectory;

        public FileOpener(MoodleHubService hub, string downloadDirectory)
        {
            _hub = hub;
            _downloadDirectory = downloadDirectory;
        }

        public async Task OpenAsync(string instance, ModuleContent file)
        {
            var target = FindTarget(_downloadDirectory, file);

            if (!target.Exists)
                await DownloadAsync(instance, file, target.FullName);

            // Anything else is only shown in its folder
            if (FileNames.IsDocument(target.Name))
                Process.Start(new ProcessStartInfo(target.FullName) { UseShellExecute = true });
            else
                Process.Start("explorer.exe", $"/select,\"{target.FullName}\"");
        }

        /// <summary>An up-to-date copy if there is one, otherwise the first free name.</summary>
        public static FileInfo FindTarget(string directory, ModuleContent file)
        {
            var fileName = FileNames.MakeSafe(file.FileName ?? "");
            var number = 1;

            while (true)
            {
                var target = new FileInfo(Path.Combine(directory, FileNames.WithNumber(fileName, number++)));
                if (!target.Exists || IsCurrent(target, file))
                    return target;
            }
        }

        private static bool IsCurrent(FileInfo copy, ModuleContent file)
        {
            // Without a known size it could be somebody else's file with the same name
            var sameSize = copy.Length == file.FileSize;
            var notOlder = file.TimeModified == null || copy.LastWriteTimeUtc >= file.TimeModified.Value.UtcDateTime;
            return sameSize && notOlder;
        }

        private async Task DownloadAsync(string instance, ModuleContent file, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            var unfinished = path + ".moodlehub";
            using (var download = await _hub.DownloadAsync(instance, file.FileUrl!))
            await using (var target = File.Create(unfinished))
                await download.Content.CopyToAsync(target);

            MarkAsDownloaded(unfinished);
            File.Move(unfinished, path);
        }

        // The mark browsers add too: Office opens such files in Protected View
        private static void MarkAsDownloaded(string path)
        {
            try
            {
                File.WriteAllText(path + ":Zone.Identifier", "[ZoneTransfer]\r\nZoneId=3\r\n");
            }
            catch (IOException)
            {
                // The disk does not support such marks
            }
        }
    }
}
