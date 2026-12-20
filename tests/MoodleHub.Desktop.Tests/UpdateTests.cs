using System.IO;
using System.IO.Compression;
using System.Net;
using System.Security.Cryptography;
using Microsoft.Extensions.Logging.Abstractions;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.Updates;

namespace MoodleHub.Desktop.Tests
{
    public class UpdateTests : IDisposable
    {
        private const string DownloadUrl = "https://github.test/app.zip";

        private readonly string _directory = Directory.CreateTempSubdirectory("moodlehub-").FullName;
        private readonly byte[] _archive = CreateArchive();
        private readonly FakeHandler _handler;

        private string _tag = "v1.2.0";
        private string? _digest;

        public UpdateTests()
        {
            _digest = "sha256:" + Convert.ToHexStringLower(SHA256.HashData(_archive));
            _handler = new FakeHandler(Respond);
        }

        public void Dispose() => Directory.Delete(_directory, recursive: true);

        [Fact]
        public async Task New_version_is_downloaded_and_waits()
        {
            var updates = CreateService();

            await updates.DownloadNewVersionAsync();

            Assert.Equal(new Version(1, 2, 0), updates.ReadyVersion);
            Assert.Equal("new program", File.ReadAllText(updates.ProgramPath));
            Assert.Single(Directory.GetFiles(Path.GetDirectoryName(updates.ProgramPath)!));
        }

        [Fact]
        public void Version_is_shown_with_three_numbers()
            => Assert.EndsWith(" 1.1.0", CreateService().VersionText);

        [Theory]
        [InlineData("v1.1.0")]
        [InlineData("v1.0.9")]
        [InlineData("nightly")]
        public async Task Same_or_older_version_is_not_downloaded(string tag)
        {
            _tag = tag;

            await CreateService().DownloadNewVersionAsync();

            Assert.Single(_handler.Requests);
        }

        [Theory]
        [InlineData("sha256:0000")]
        [InlineData(null)]
        public async Task File_with_another_hash_is_refused(string? digest)
        {
            _digest = digest;
            var updates = CreateService();

            await updates.DownloadNewVersionAsync();

            Assert.Null(updates.ReadyVersion);
            Assert.False(File.Exists(updates.ProgramPath));
        }

        [Fact]
        public async Task Nothing_is_asked_when_updates_are_off()
        {
            var updates = CreateService();
            updates.IsEnabled = false;

            await updates.DownloadNewVersionAsync();

            Assert.Empty(_handler.Requests);
        }

        [Fact]
        public async Task Build_with_libraries_next_to_it_is_left_alone()
        {
            File.WriteAllText(Path.Combine(_directory, "MoodleHub.dll"), "");

            await CreateService().DownloadNewVersionAsync();

            Assert.Empty(_handler.Requests);
        }

        [Fact]
        public void Old_download_is_deleted()
        {
            var updates = CreateService();
            Directory.CreateDirectory(Path.GetDirectoryName(updates.ProgramPath)!);
            File.WriteAllText(updates.ProgramPath, "a program without a version");

            Assert.False(updates.IsReadyToInstall());
            Assert.False(File.Exists(updates.ProgramPath));
        }

        [Fact]
        public async Task Program_is_replaced_once_the_old_one_ends()
        {
            var target = Path.Combine(_directory, "MoodleHub.exe");
            var update = Path.Combine(_directory, "update.exe");
            File.WriteAllText(target, "old");
            File.WriteAllText(update, "new");

            var running = File.Open(target, FileMode.Open, FileAccess.Read, FileShare.Read);
            var installing = UpdateInstaller.ReplaceAsync(update, target);
            await Task.Delay(400);
            Assert.False(installing.IsCompleted);
            running.Dispose();

            Assert.True(await installing);
            Assert.Equal("new", File.ReadAllText(target));
            Assert.False(File.Exists(target + ".new"));
        }

        private UpdateService CreateService()
            => new UpdateService(
                new ReleaseClient(_handler),
                new SettingsStore(Path.Combine(_directory, "desktop.json"), NullLogger<SettingsStore>.Instance),
                new InstalledApp(Path.Combine(_directory, "MoodleHub.exe"), new Version(1, 1, 0, 0)),
                Path.Combine(_directory, "update"),
                NullLogger<UpdateService>.Instance);

        private HttpResponseMessage Respond(RecordedRequest request)
        {
            if (request.Uri.AbsoluteUri == DownloadUrl)
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(_archive) };

            var digest = _digest == null ? "null" : $"\"{_digest}\"";
            return FakeHandler.JsonResponse(
                $$"""{"tag_name":"{{_tag}}","assets":[{"name":"{{UpdateService.AssetName}}","browser_download_url":"{{DownloadUrl}}","digest":{{digest}}}]}""");
        }

        private static byte[] CreateArchive()
        {
            using var stream = new MemoryStream();
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
            using (var writer = new StreamWriter(archive.CreateEntry("MoodleHub/MoodleHub.exe").Open()))
                writer.Write("new program");

            return stream.ToArray();
        }
    }
}
