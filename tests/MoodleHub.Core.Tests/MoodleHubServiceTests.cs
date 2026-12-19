using System.Net;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Core.Tests
{
    public class MoodleHubServiceTests
    {
        private static readonly DateTimeOffset Now = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);

        private const string InvalidToken = """{"exception":"moodle_exception","errorcode":"invalidtoken","message":"Invalid token"}""";

        private static MoodleHubService Hub(FakeHandler handler, ITokenStore? tokens = null, int cacheMinutes = 10)
            => Services(handler, tokens, cacheMinutes).GetRequiredService<MoodleHubService>();

        private static AccountService Accounts(FakeHandler handler, ITokenStore? tokens = null)
            => Services(handler, tokens).GetRequiredService<AccountService>();

        private static ServiceProvider Services(FakeHandler handler, ITokenStore? tokens = null, int cacheMinutes = 10)
        {
            var services = new ServiceCollection().AddMoodleHubCore();
            services.Configure<MoodleOptions>(o =>
            {
                o.ContentCacheMinutes = cacheMinutes;
                o.Instances =
                [
                    new() { Name = "a", BaseUrl = "https://a.test" },
                    new() { Name = "b", BaseUrl = "https://b.test/moodle/" },
                ];
            });
            services.AddSingleton(tokens ?? new FakeTokenStore("a", "b"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(handler);
            return services.BuildServiceProvider();
        }

        private static FakeHandler Handler(Func<string, string, string> respond) => new(r => FakeHandler.JsonResponse(
            r.Function == "core_webservice_get_site_info" ? """{"userid":1}""" : respond(r.Uri.Host, r.Function)));

        [Fact]
        public async Task One_unreachable_instance_still_gives_partial_results()
        {
            var hub = Hub(new FakeHandler(r => r.Uri.Host == "b.test"
                ? throw new HttpRequestException("connection refused")
                : FakeHandler.JsonResponse(r.Function == "core_webservice_get_site_info"
                    ? """{"userid":1}"""
                    : """[{"id":5,"fullname":"Algorithms &amp; data","shortname":"AD"}]""")));

            var result = await hub.GetCoursesAsync();

            var course = Assert.Single(result.Items);
            Assert.Equal(("a", "Algorithms & data", "https://a.test/course/view.php?id=5"), (course.Instance, course.FullName, course.Url));
            var error = Assert.Single(result.Errors);
            Assert.Equal(("b", MoodleErrorCodes.Unreachable, false), (error.Instance, error.Code, error.LoginRequired));
        }

        [Fact]
        public async Task Invalid_token_is_marked_as_login_required()
        {
            var result = await Hub(Handler((host, _) => host == "a.test" ? InvalidToken : "[]")).GetCoursesAsync();

            var error = Assert.Single(result.Errors);
            Assert.Equal(("a", true), (error.Instance, error.LoginRequired));
        }

        [Fact]
        public async Task Deadlines_of_all_instances_are_sorted_by_time()
        {
            static string Events(params (int Id, int Time)[] events) =>
                $$"""{"events":[{{string.Join(",", events.Select(e => $$"""{"id":{{e.Id}},"name":"e{{e.Id}}","timesort":{{e.Time}}}"""))}}],"lastid":1}""";

            var hub = Hub(Handler((host, _) => host == "a.test"
                ? Events((1, 1700000300), (2, 1700000900))
                : Events((3, 1700000100), (4, 1700000600))));

            var result = await hub.GetDeadlinesAsync(Now, Now.AddDays(14));

            Assert.Equal(["b:3", "a:1", "b:4", "a:2"], result.Items.Select(d => $"{d.Instance}:{d.EventId}"));
            Assert.Empty(result.Errors);
        }

        [Fact]
        public async Task Grades_get_course_names()
        {
            var hub = Hub(Handler((_, function) => function == "gradereport_overview_get_course_grades"
                ? """{"grades":[{"courseid":5,"grade":"90.00","rawgrade":"90"}]}"""
                : """[{"id":5,"fullname":"Algorithms"}]"""), new FakeTokenStore("a"));

            var grade = Assert.Single((await hub.GetGradesAsync()).Items);

            Assert.Equal(new HubGrade("a", 5, "Algorithms", "90.00", 90), grade);
        }

        private static string Materials(string function) => function == "core_enrol_get_users_courses"
            ? """[{"id":5,"fullname":"Algorithms"}]"""
            : """
          [{"id":1,"name":"Week 1","modules":[
            {"id":10,"name":"Prednáška 1","modname":"folder","contents":[{"type":"file","filename":"x.pdf"},{"type":"file","filename":"y.pdf"}]},
            {"id":11,"name":"Files","modname":"folder","contents":[{"type":"file","filename":"PREDNASKA-2.pdf"},{"type":"file","filename":"z.pdf"}]},
            {"id":12,"name":"Quiz","modname":"quiz"}]}]
          """;

        [Fact]
        public async Task Search_ignores_case_and_diacritics()
        {
            var result = await Hub(Handler((_, f) => Materials(f)), new FakeTokenStore("a")).SearchMaterialsAsync("prednaska");

            Assert.Equal([10, 11], result.Items.Select(m => m.ModuleId));
            Assert.Equal(["x.pdf", "y.pdf"], result.Items[0].Files.Select(f => f.FileName));
            Assert.Equal(["PREDNASKA-2.pdf"], result.Items[1].Files.Select(f => f.FileName));
        }

        [Theory]
        [InlineData(10, 1)]
        [InlineData(0, 2)]
        public async Task Search_uses_the_content_cache(int cacheMinutes, int expectedRequests)
        {
            var handler = Handler((_, f) => Materials(f));
            var hub = Hub(handler, new FakeTokenStore("a"), cacheMinutes);

            await hub.SearchMaterialsAsync("x");
            await hub.SearchMaterialsAsync("y");

            Assert.Equal(expectedRequests, handler.Requests.Count(r => r.Function == "core_course_get_contents"));
        }

        [Fact]
        public async Task Refresh_bypasses_the_content_cache()
        {
            var handler = Handler((_, f) => Materials(f));
            var hub = Hub(handler, new FakeTokenStore("a"));

            await hub.GetCourseContentsAsync("a", 5);
            await hub.GetCourseContentsAsync("a", 5, refresh: true);
            await hub.GetCourseContentsAsync("a", 5);

            Assert.Equal(2, handler.Requests.Count(r => r.Function == "core_course_get_contents"));
        }

        [Fact]
        public async Task Search_reports_a_single_broken_course_and_keeps_the_rest()
        {
            var hub = Hub(new FakeHandler(r => FakeHandler.JsonResponse(r.Function switch
            {
                "core_webservice_get_site_info" => """{"userid":1}""",
                "core_enrol_get_users_courses" => """[{"id":5,"fullname":"Good"},{"id":6,"fullname":"Bad"}]""",
                _ when r.Form["courseid"] == "6" => """{"exception":"e","errorcode":"requireloginerror","message":"Hidden"}""",
                _ => Materials(r.Function),
            })), new FakeTokenStore("a"));

            var result = await hub.SearchMaterialsAsync("quiz");

            Assert.Equal(5, Assert.Single(result.Items).CourseId);
            Assert.Equal(6, Assert.Single(result.Errors, e => e.Instance == "a").CourseId);
        }

        [Fact]
        public async Task Instance_status_covers_all_login_states()
        {
            var loggedOut = Accounts(FakeHandler.Json("{}"), new FakeTokenStore());
            Assert.All(await loggedOut.GetInstancesAsync(), s => Assert.Equal(LoginState.LoggedOut, s.Login));

            var mixed = Accounts(new FakeHandler(r => r.Uri.Host == "a.test"
                ? FakeHandler.JsonResponse(InvalidToken)
                : new(HttpStatusCode.BadGateway)));
            Assert.Equal([LoginState.TokenInvalid, LoginState.Unavailable], (await mixed.GetInstancesAsync()).Select(s => s.Login));
        }

        [Fact]
        public async Task Login_stores_the_token_and_logout_forgets_it()
        {
            var tokens = new FakeTokenStore();
            var handler = new FakeHandler(r => FakeHandler.JsonResponse(r.Uri.AbsolutePath == "/login/token.php"
                ? """{"token":"new"}"""
                : """{"userid":7,"fullname":"Student"}"""));
            var accounts = Accounts(handler, tokens);
            var instance = new MoodleInstance { Name = "a", BaseUrl = "https://a.test" };

            var site = await accounts.LoginAsync("A", "student", "secret");

            Assert.Equal(7, site.UserId);
            Assert.Equal("new", handler.Requests[^1].Form["wstoken"]);
            Assert.Equal("new", await tokens.GetAsync(instance));

            await accounts.LogoutAsync("a");
            Assert.Null(await tokens.GetAsync(instance));
        }

        [Fact]
        public async Task Unknown_instance_is_rejected()
            => await Assert.ThrowsAsync<UnknownMoodleInstanceException>(
                () => Hub(FakeHandler.Json("{}")).GetCourseContentsAsync("nope", 1));
    }
}
