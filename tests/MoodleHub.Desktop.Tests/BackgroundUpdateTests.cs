using System.IO;
using System.Net;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    public class BackgroundUpdateTests
    {
        private string _module = "Prednáška 1";
        private bool _down;
        private bool _downB;
        private TaskCompletionSource? _gate;

        private readonly MoodleHubService _hub;
        private readonly FakeHandler _handler;
        private readonly FakeNavigator _navigator = new();

        public BackgroundUpdateTests()
        {
            _handler = new FakeHandler(Respond);
            var services = new ServiceCollection().AddMoodleHubCore();
            services.Configure<MoodleOptions>(o => o.Instances =
                [new() { Name = "a", BaseUrl = "https://a.test" }, new() { Name = "b", BaseUrl = "https://b.test" }]);
            services.AddSingleton<ITokenStore>(new FakeTokenStore("a", "b"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(_handler);
            _hub = services.BuildServiceProvider().GetRequiredService<MoodleHubService>();
        }

        private HttpResponseMessage Respond(RecordedRequest request)
        {
            _gate?.Task.Wait();
            if (_down || (_downB && request.Uri.Host == "b.test"))
                return new(HttpStatusCode.ServiceUnavailable);

            var id = request.Uri.Host == "a.test" ? 1 : 2;
            return FakeHandler.JsonResponse(request.Function switch
            {
                "core_webservice_get_site_info" => """{"userid":1}""",
                "core_calendar_get_action_events_by_timesort" =>
                    $$"""{"events":[{"id":{{id}},"name":"{{request.Uri.Host}}","timesort":{{DateTimeOffset.UtcNow.AddDays(10 + id).ToUnixTimeSeconds() / 86400 * 86400}}}],"lastid":1}""",
                _ => $$"""
                [{"id":1,"name":"Týždeň 1","modules":[{"id":1,"name":"{{_module}}","modname":"page","url":"https://a.test/1"}]},
                 {"id":2,"name":"Týždeň 2","modules":[{"id":2,"name":"Test","modname":"quiz","url":"https://a.test/2"}]}]
                """,
            });
        }

        private CourseViewModel Course()
            => new CourseViewModel(
                _hub,
                new ContentItemFactory(new FileOpener(_hub, Path.GetTempPath()), _navigator),
                new CourseLink("a", 5, "Algoritmy"),
                _navigator);

        private int ContentRequests => _handler.Requests.Count(r => r.Function == "core_course_get_contents");

        [Fact]
        public async Task Unchanged_course_is_checked_but_not_redrawn()
        {
            var page = Course();
            await page.LoadAsync();
            var shown = page.Contents.Rows;

            await page.LoadAsync();

            Assert.Equal(2, ContentRequests);
            Assert.Same(shown, page.Contents.Rows);
        }

        [Fact]
        public async Task Old_content_stays_visible_without_a_progress_bar_until_the_new_one_arrives()
        {
            var page = Course();
            await page.LoadAsync();
            page.Contents.Rows[1].IsExpanded = false;
            _module = "Prednáška 1 (opravená)";
            _gate = new TaskCompletionSource();

            var update = page.LoadAsync();

            Assert.False(page.IsLoading);
            Assert.True(page.IsReady);
            Assert.Equal("Prednáška 1", page.Contents.Rows[0].Items[0].Title);

            _gate.SetResult();
            await update;

            Assert.Equal("Prednáška 1 (opravená)", page.Contents.Rows[0].Items[0].Title);
            Assert.Equal([true, false], page.Contents.Rows.Select(s => s.IsExpanded));
        }

        [Fact]
        public async Task Failed_update_keeps_the_old_content_and_says_so()
        {
            var page = Course();
            await page.LoadAsync();
            var shown = page.Contents.Rows;
            _down = true;

            await page.LoadAsync();
            Assert.Same(shown, page.Contents.Rows);
            Assert.NotNull(page.Notice);

            _down = false;
            await page.LoadAsync();
            Assert.Null(page.Notice);
            Assert.True(page.IsReady);
        }

        [Fact]
        public async Task Deadlines_of_an_instance_that_does_not_answer_are_kept()
        {
            var page = new DeadlinesViewModel(_hub, new DeadlineRowFactory(new CourseCatalog(_hub), _navigator));
            await page.LoadAsync();
            _downB = true;

            await page.LoadAsync();

            Assert.Equal(["a.test", "b.test"], page.Rows.SelectMany(g => g.Rows).Select(r => r.Name));
            Assert.NotNull(page.Notice);
        }
    }
}
