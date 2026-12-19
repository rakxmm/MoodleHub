using MoodleHub.Core.Configuration;

namespace MoodleHub.Core.Tests
{
    public class MoodleAddressTests
    {
        [Theory]
        [InlineData("https://fridle.kst.fri.uniza.sk", "https://fridle.kst.fri.uniza.sk")]
        [InlineData("  fridle.kst.fri.uniza.sk/ ", "https://fridle.kst.fri.uniza.sk")]
        [InlineData("http://moodle.example.test/login/index.php", "https://moodle.example.test")]
        [InlineData("https://example.test/moodle/course/view.php?id=5#x", "https://example.test/moodle")]
        [InlineData("https://example.test:8443/my/", "https://example.test:8443")]
        [InlineData("http://127.0.0.1:9010/my", "http://127.0.0.1:9010")]
        [InlineData("", null)]
        [InlineData("fridle", null)]
        [InlineData("ftp://example.test", null)]
        [InlineData("https://user:pass@example.test", null)]
        public void Understands_what_people_copy_from_the_browser(string text, string? expected)
            => Assert.Equal(expected, MoodleAddress.ToBaseUrl(text));

        [Theory]
        [InlineData("https://fridle.kst.fri.uniza.sk", "fridle")]
        [InlineData("https://moodle.uniza.sk", "uniza-2")]
        [InlineData("https://www.moodle.example.test", "example")]
        [InlineData("http://127.0.0.1:9010", "moodle")]
        public void Suggests_a_short_unique_name(string url, string expected)
            => Assert.Equal(expected, MoodleAddress.SuggestName(url, ["UNIZA"]));
    }
}
