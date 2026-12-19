using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    public class CoursePreloadTests
    {
        private readonly FakeHandler _handler = new FakeHandler(Respond);
        private readonly ShellViewModel _shell;

        public CoursePreloadTests()
        {
            var services = new ServiceCollection();
            services.AddMoodleHubCore();
            services.AddMoodleHubDesktop(Path.Combine(Path.GetTempPath(), "moodlehub-missing.json"), Path.GetTempPath());
            services.Configure<MoodleOptions>(x => x.Instances = [new MoodleInstance { Name = "a", BaseUrl = "https://a.test" }]);
            services.AddSingleton<ITokenStore>(new FakeTokenStore("a"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(_handler);
            _shell = services.BuildServiceProvider().GetRequiredService<ShellViewModel>();
        }

        private IEnumerable<string> LoadedCourses => _handler.Requests
            .Where(x => x.Function == "core_course_get_contents")
            .Select(x => x.Form["courseid"]);

        [Fact]
        public async Task Courses_are_loaded_after_the_start_without_a_click()
        {
            await _shell.StartAsync();

            Assert.Equal(["1", "2", "3"], LoadedCourses.Order());
            Assert.IsType<OverviewViewModel>(_shell.Current);
        }

        [Fact]
        public async Task Preloaded_course_opens_at_once()
        {
            await _shell.StartAsync();

            _shell.OpenCourse(_shell.Catalog.Courses[2]);

            var page = Assert.IsType<CourseViewModel>(_shell.Current);
            Assert.False(page.IsLoading);
            Assert.Single(page.Contents.Rows);
        }

        private static HttpResponseMessage Respond(RecordedRequest request)
            => FakeHandler.JsonResponse(request.Function switch
            {
                "core_webservice_get_site_info" => """{"userid":1}""",
                "core_enrol_get_users_courses" => """[{"id":1,"fullname":"A"},{"id":2,"fullname":"B"},{"id":3,"fullname":"C"}]""",
                "core_calendar_get_action_events_by_timesort" => """{"events":[]}""",
                _ => """[{"id":1,"name":"Week 1","modules":[{"id":1,"name":"Quiz","modname":"quiz","url":"https://a.test/1"}]}]""",
            });
    }
}
