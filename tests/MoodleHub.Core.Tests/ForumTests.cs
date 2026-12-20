using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Core.Tests
{
    public class ForumTests
    {
        [Fact]
        public async Task Discussions_are_read_from_all_pages()
        {
            static string Page(int firstId, int count)
            {
                var items = Enumerable.Range(firstId, count).Select(x => $$"""{"id":{{x + 1000}},"discussion":{{x}},"name":"D","numreplies":"2","pinned":true}""");
                return $$"""{"discussions":[{{string.Join(",", items)}}]}""";
            }

            // Discussion 100 has moved to the second page meanwhile
            var handler = new FakeHandler(x => FakeHandler.JsonResponse(x.Form["page"] == "0" ? Page(1, 100) : Page(100, 5)));

            var discussions = await TestData.Client(handler).GetDiscussionsAsync(7);

            Assert.Equal(Enumerable.Range(1, 104).Select(x => (long)x), discussions.Select(x => x.Id));
            Assert.Equal((2, true), (discussions[0].NumReplies, discussions[0].Pinned));
            Assert.Equal("7", handler.Requests[0].Form["forumid"]);
        }

        [Fact]
        public async Task Reply_is_sent_as_the_user_wrote_it()
        {
            var handler = FakeHandler.Json("""{"postid":8,"warnings":[{"warningcode":"x","message":"Something minor"}]}""");
            var services = new ServiceCollection().AddMoodleHubCore();
            services.Configure<MoodleOptions>(x => x.Instances = [TestData.Uniza]);
            services.AddSingleton<ITokenStore>(new FakeTokenStore("uniza"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(handler);
            var hub = services.BuildServiceProvider().GetRequiredService<MoodleHubService>();

            await hub.ReplyAsync("uniza", 4, "Re: Č. 1", " a < b & c\r\n<script>x</script>\nkoniec č. 2 ");

            var form = Assert.Single(handler.Requests).Form;
            Assert.Equal("mod_forum_add_discussion_post", form["wsfunction"]);
            Assert.Equal(("4", "Re: Č. 1"), (form["postid"], form["subject"]));
            Assert.Equal("a &lt; b &amp; c<br />&lt;script&gt;x&lt;/script&gt;<br />koniec č. 2", form["message"]);
        }

        [Fact]
        public async Task Refused_reply_is_an_error()
        {
            var handler = FakeHandler.Json("""{"postid":0,"warnings":[{"warningcode":"nopost","message":"You cannot post here"}]}""");

            var e = await Assert.ThrowsAsync<MoodleException>(() => TestData.Client(handler).AddReplyAsync(4, "Re", "text"));

            Assert.Equal("You cannot post here", e.Message);
        }

        [Fact]
        public async Task Attachments_of_posts_can_be_downloaded()
        {
            var handler = FakeHandler.Json("""
            {"posts":[{"id":1,"parentid":null,"subject":"Hi","message":"<p>Text</p>","author":{"id":3,"fullname":"Teacher"},"timecreated":1700000000,
              "attachments":[{"filename":"a.pdf","filesize":5,"url":"https://moodle.example.test/pluginfile.php/9/mod_forum/attachment/1/a.pdf?forcedownload=1"},
                             {"filename":"b.pdf","filesize":5,"url":"https://evil.test/pluginfile.php/9/b.pdf"}]},
              {"id":2,"parentid":1,"author":null,"attachments":[]}]}
            """);

            var posts = await TestData.Client(handler).GetPostsAsync(4);

            Assert.Equal([0L, 1L], posts.Select(x => x.ParentId));
            Assert.Equal("Teacher", posts[0].Author!.FullName);
            Assert.Equal("https://moodle.example.test/webservice/pluginfile.php/9/mod_forum/attachment/1/a.pdf?forcedownload=1", posts[0].Attachments[0].FileUrl);

            // Not a file of this Moodle: the address stays and the download refuses it
            await Assert.ThrowsAsync<MoodleFileUrlException>(() => TestData.Client(handler).DownloadAsync(posts[0].Attachments[1].FileUrl!));
        }
    }
}
