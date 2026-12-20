using System.IO;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.Tests
{
    public class FileOpenerTests : IDisposable
    {
        private readonly string _directory = Directory.CreateTempSubdirectory("moodlehub-").FullName;

        public void Dispose() => Directory.Delete(_directory, recursive: true);

        [Fact]
        public void A_current_copy_is_reused()
        {
            Write("a.pdf", 10);

            var target = FindTarget(10, DateTimeOffset.UtcNow.AddDays(-1));

            Assert.Equal("a.pdf", target.Name);
            Assert.True(target.Exists);
        }

        [Fact]
        public void A_file_with_another_size_gets_a_new_name()
        {
            Write("a.pdf", 10);
            Write("a (2).pdf", 20);

            var target = FindTarget(30, null);

            Assert.Equal("a (3).pdf", target.Name);
            Assert.False(target.Exists);
        }

        [Fact]
        public void A_newer_file_gets_a_new_name()
        {
            Write("a.pdf", 10);

            var target = FindTarget(10, DateTimeOffset.UtcNow.AddDays(1));

            Assert.Equal("a (2).pdf", target.Name);
            Assert.False(target.Exists);
        }

        [Fact]
        public void A_file_of_unknown_size_does_not_open_another_one()
        {
            Write("a.pdf", 10);

            var target = FindTarget(0, null);

            Assert.Equal("a (2).pdf", target.Name);
        }

        private FileInfo FindTarget(long size, DateTimeOffset? modified)
            => FileOpener.FindTarget(_directory, new ModuleContent { FileName = "a.pdf", FileSize = size, TimeModified = modified });

        private void Write(string name, int size)
            => File.WriteAllBytes(Path.Combine(_directory, name), new byte[size]);
    }
}
