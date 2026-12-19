using System.Net;
using System.Net.Http.Headers;
using System.Text;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;

namespace MoodleHub.Core.Tests
{
    public class MoodleFileTests
    {
        private const string File = "https://moodle.example.test/webservice/pluginfile.php/12/mod_resource/content/0/a%20b.pdf";

        [Theory]
        [InlineData(File, File + "?token=t%261")]
        [InlineData(File + "?forcedownload=1", File + "?forcedownload=1&token=t%261")]
        [InlineData(File + "#page=2", File + "?token=t%261")]
        [InlineData("https://MOODLE.example.test:443/webservice/pluginfile.php?file=%2F12%2Fa.pdf",
            "https://moodle.example.test/webservice/pluginfile.php?file=%2F12%2Fa.pdf&token=t%261")]
        public void Adds_token_to_files_of_the_instance(string url, string expected)
            => Assert.Equal(expected, MoodleFileUrl.WithToken(TestData.Uniza, url, "t&1").AbsoluteUri);

        [Theory]
        [InlineData("https://evil.test/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("https://moodle.example.test.evil.test/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("https://moodle.example.test@evil.test/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("https://user@moodle.example.test/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("http://moodle.example.test/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("https://moodle.example.test:8443/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("https://moodle.example.test/other-app/collect.php")]
        [InlineData("https://moodle.example.test/webservice/pluginfile.phpx/12/a.pdf")]
        [InlineData("https://moodle.example.test/webservice/pluginfile.php/../../other/a.pdf")]
        [InlineData("https://moodle.example.test/webservice/pluginfile.php/..%2F..%2Fother/a.pdf")]
        [InlineData("/webservice/pluginfile.php/12/a.pdf")]
        [InlineData("")]
        public async Task Refuses_other_urls_without_sending_anything(string url)
        {
            var handler = FakeHandler.Json("{}");

            await Assert.ThrowsAsync<MoodleFileUrlException>(() => TestData.Client(handler).DownloadAsync(url));

            Assert.Empty(handler.Requests);
        }

        [Fact]
        public void Https_file_is_refused_for_an_http_instance()
        {
            var local = new MoodleInstance { Name = "local", BaseUrl = "http://localhost/moodle" };

            Assert.Throws<MoodleFileUrlException>(
                () => MoodleFileUrl.WithToken(local, "https://localhost/moodle/webservice/pluginfile.php/1/a.pdf", "t"));
            Assert.Throws<MoodleFileUrlException>(
                () => MoodleFileUrl.WithToken(local, "http://localhost/webservice/pluginfile.php/1/a.pdf", "t"));
            Assert.Equal("http://localhost/moodle/webservice/pluginfile.php/1/a.pdf?token=t",
                MoodleFileUrl.WithToken(local, "http://localhost/moodle/webservice/pluginfile.php/1/a.pdf", "t").AbsoluteUri);
        }

        [Fact]
        public async Task Downloads_content_with_name_and_type()
        {
            var handler = new FakeHandler(_ =>
            {
                var content = new ByteArrayContent(Encoding.UTF8.GetBytes("data"));
                content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("inline") { FileNameStar = "Prednáška.pdf" };
                return new(HttpStatusCode.OK) { Content = content };
            });

            using var file = await TestData.Client(handler).DownloadAsync(File);

            Assert.Equal(("Prednáška.pdf", "application/pdf", 4L), (file.FileName, file.ContentType, file.Length));
            Assert.Equal("data", await new StreamReader(file.Content).ReadToEndAsync());
            Assert.EndsWith("?token=token-uniza", Assert.Single(handler.Requests).Uri.ToString());
        }

        [Fact]
        public async Task Expired_token_during_download_is_detected()
        {
            var handler = FakeHandler.Json("""{"error":"Invalid token","errorcode":"invalidtoken"}""");

            await Assert.ThrowsAsync<MoodleInvalidTokenException>(() => TestData.Client(handler).DownloadAsync(File));
        }
    }
}
