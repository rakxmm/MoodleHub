using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.Updates
{
    /// <summary>
    /// Downloads a new version in the background. It waits in its own folder until the next start,
    /// when <see cref="UpdateInstaller"/> puts it in place of the old one.
    /// </summary>
    public partial class UpdateService : ObservableObject
    {
        private const string ProgramName = "MoodleHub.exe";

        private readonly ReleaseClient _releaseClient;
        private readonly SettingsStore _settingsStore;
        private readonly InstalledApp _app;
        private readonly string _directory;
        private readonly ILogger<UpdateService> _logger;

        /// <summary>The downloaded version that waits for the next start.</summary>
        [ObservableProperty]
        private Version? _readyVersion;

        public UpdateService(
            ReleaseClient releaseClient,
            SettingsStore settingsStore,
            InstalledApp app,
            string directory,
            ILogger<UpdateService> logger)
        {
            _releaseClient = releaseClient;
            _settingsStore = settingsStore;
            _app = app;
            _directory = directory;
            _logger = logger;
            ProgramPath = Path.Combine(directory, ProgramName);
        }

        public static string AssetName
            => $"MoodleHub-windows-{RuntimeInformation.ProcessArchitecture.ToString().ToLowerInvariant()}.zip";

        public string VersionText => _app.VersionText;

        /// <summary>Where the downloaded program waits.</summary>
        public string ProgramPath { get; }

        public bool IsEnabled
        {
            get => _settingsStore.Settings.AutomaticUpdates;
            set => _settingsStore.Update(x => x.AutomaticUpdates = value);
        }

        /// <summary>True when a newer version was downloaded the last time. Deletes what is no longer needed.</summary>
        public bool IsReadyToInstall()
        {
            var isNewer = File.Exists(ProgramPath) && GetVersion(ProgramPath) > _app.Version;
            if (!isNewer)
                DeleteDownloads();

            return isNewer && IsEnabled && _app.CanBeUpdated;
        }

        /// <summary>Never throws: without an update the app works as before.</summary>
        public async Task DownloadNewVersionAsync()
        {
            if (!IsEnabled || !_app.CanBeUpdated)
                return;

            try
            {
                var release = await _releaseClient.GetLatestAsync();
                var version = release?.Version;
                var asset = release?.Assets.FirstOrDefault(x => x.Name == AssetName);
                if (asset == null || version == null || Normalize(version) <= Normalize(_app.Version))
                    return;

                if (!File.Exists(ProgramPath) || GetVersion(ProgramPath) < Normalize(version))
                    await DownloadAsync(asset);

                ReadyVersion = version;
            }
            catch (Exception e)
            {
                _logger.LogWarning(e, "The new version could not be downloaded.");
            }
        }

        private async Task DownloadAsync(ReleaseAsset asset)
        {
            Directory.CreateDirectory(_directory);
            var archivePath = Path.Combine(_directory, asset.Name);
            await _releaseClient.DownloadAsync(asset, archivePath);

            using (var archive = ZipFile.OpenRead(archivePath))
            {
                var program = archive.Entries.FirstOrDefault(x => x.Name == ProgramName)
                    ?? throw new InvalidDataException($"There is no {ProgramName} in {asset.Name}.");

                // Moved when it is complete, so an interrupted download is never installed
                var unfinished = ProgramPath + ".part";
                program.ExtractToFile(unfinished, overwrite: true);
                File.Move(unfinished, ProgramPath, overwrite: true);
            }
            File.Delete(archivePath);
        }

        private void DeleteDownloads()
        {
            try
            {
                if (Directory.Exists(_directory))
                    Directory.Delete(_directory, recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The installer may still be closing, the next start deletes it
            }
        }

        private static Version GetVersion(string path)
        {
            var info = FileVersionInfo.GetVersionInfo(path);
            return new Version(info.FileMajorPart, info.FileMinorPart, info.FileBuildPart, info.FilePrivatePart);
        }

        // 1.2.3 is smaller than 1.2.3.0 for .NET, although it is the same version
        private static Version Normalize(Version version)
            => new Version(version.Major, version.Minor, Math.Max(0, version.Build), Math.Max(0, version.Revision));
    }
}
