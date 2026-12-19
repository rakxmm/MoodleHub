using System.IO;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.Tests
{
    public class FileNamesTests
    {
        [Theory]
        [InlineData("Prednáška 1.pdf", "Prednáška 1.pdf")]
        [InlineData(@"..\..\evil.exe", ".._.._evil.exe")]
        [InlineData("../evil.pdf", ".._evil.pdf")]
        [InlineData("a:b?.pdf", "a_b_.pdf")]
        [InlineData("..", "_")]
        [InlineData("", "_")]
        [InlineData("con.txt", "_con.txt")]
        [InlineData("LPT1", "_LPT1")]
        [InlineData("názov. ", "názov")]
        public void Names_from_the_server_stay_in_the_folder(string name, string expected)
        {
            var directory = Path.GetFullPath("downloads");

            var safe = FileNames.MakeSafe(name);

            Assert.Equal(expected, safe);
            Assert.Equal(directory, Path.GetDirectoryName(Path.GetFullPath(Path.Combine(directory, safe))));
        }

        [Fact]
        public void Long_names_keep_their_extension()
        {
            var safe = FileNames.MakeSafe(new string('a', 300) + ".pdf");

            Assert.Equal(100, safe.Length);
            Assert.EndsWith(".pdf", safe);
        }
    }
}
