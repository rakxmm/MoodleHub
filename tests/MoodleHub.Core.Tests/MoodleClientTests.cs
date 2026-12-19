using System.Net;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;

namespace MoodleHub.Core.Tests
{
    public class MoodleClientTests
    {
        private static readonly DateTimeOffset From = DateTimeOffset.FromUnixTimeSeconds(1_700_000_000);

        [Fact]
        public async Task Posts_token_function_and_params_as_form()
        {
            var handler = FakeHandler.Json("[]");

            await TestData.Client(handler).GetCourseContentsAsync(42);

            var request = Assert.Single(handler.Requests);
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://moodle.example.test/webservice/rest/server.php?moodlewsrestformat=json", request.Uri.ToString());
            Assert.Equal("token-uniza", request.Form["wstoken"]);
            Assert.Equal("core_course_get_contents", request.Function);
            Assert.Equal("42", request.Form["courseid"]);
        }

        [Fact]
        public async Task Exception_in_http_200_becomes_MoodleException()
        {
            var handler = FakeHandler.Json(
                """{"exception":"required_capability_exception","errorcode":"invalidparameter","message":"Invalid parameter"}""");

            var e = await Assert.ThrowsAsync<MoodleException>(() => TestData.Client(handler).GetCourseContentsAsync(1));

            Assert.Equal("invalidparameter", e.ErrorCode);
            Assert.Equal("Invalid parameter", e.Message);
            Assert.Equal("uniza", e.Instance);
        }

        [Theory]
        [InlineData("nopermissions")]
        [InlineData("nopermissiontoviewgrades")]
        public async Task Missing_permission_has_its_own_exception(string code)
        {
            var handler = FakeHandler.Json($$"""{"exception":"moodle_exception","errorcode":"{{code}}","message":"Hidden"}""");

            var e = await Assert.ThrowsAsync<MoodleAccessDeniedException>(() => TestData.Client(handler).GetCourseContentsAsync(1));

            Assert.Equal((code, "Hidden"), (e.ErrorCode, e.Message));
        }

        [Fact]
        public async Task Invalid_token_has_its_own_exception()
        {
            var handler = FakeHandler.Json(
                """{"exception":"core\\exception\\moodle_exception","errorcode":"invalidtoken","message":"Invalid token"}""");

            await Assert.ThrowsAsync<MoodleInvalidTokenException>(() => TestData.Client(handler).GetSiteInfoAsync());
        }

        [Fact]
        public async Task Missing_token_fails_without_a_request()
        {
            var handler = FakeHandler.Json("{}");
            var client = new MoodleClient(TestData.Uniza, handler, new FakeTokenStore(), 4);

            var e = await Assert.ThrowsAsync<MoodleInvalidTokenException>(() => client.GetSiteInfoAsync());

            Assert.Equal(MoodleErrorCodes.NotLoggedIn, e.ErrorCode);
            Assert.Empty(handler.Requests);
        }

        [Theory]
        [InlineData(HttpStatusCode.ServiceUnavailable, MoodleErrorCodes.HttpError)]
        [InlineData(HttpStatusCode.TemporaryRedirect, MoodleErrorCodes.Redirect)]
        [InlineData(HttpStatusCode.OK, MoodleErrorCodes.InvalidResponse)]
        public async Task Unusable_http_answers_become_MoodleException(HttpStatusCode status, string code)
        {
            var handler = new FakeHandler(_ => new(status) { Content = new StringContent("<html>maintenance</html>") });

            var e = await Assert.ThrowsAsync<MoodleException>(() => TestData.Client(handler).GetSiteInfoAsync());

            Assert.Equal(code, e.ErrorCode);
        }

        [Fact]
        public async Task Reads_mixed_number_bool_and_string_types()
        {
            var handler = FakeHandler.Json("""
            [{"id":"7","name":2026,"visible":true,"uservisible":1,"modules":[
              {"id":8,"name":"Lecture","modname":"resource","visible":"1","uservisible":"true","contents":[
                {"type":"file","filename":"a.pdf","filesize":"1024","timemodified":0}]}]}]
            """);

            var section = Assert.Single(await TestData.Client(handler).GetCourseContentsAsync(1));

            Assert.Equal((7, "2026", 1, true), (section.Id, section.Name, section.Visible, section.UserVisible));
            var module = Assert.Single(section.Modules);
            Assert.Equal((1, true), (module.Visible, module.UserVisible));
            var file = Assert.Single(module.Contents);
            Assert.Equal(1024, file.FileSize);
            Assert.Null(file.TimeModified);
        }

        [Fact]
        public async Task Reads_grades_that_are_numbers_strings_or_missing()
        {
            var handler = FakeHandler.Json("""
            {"grades":[{"courseid":1,"grade":"85.00","rawgrade":"85.5"},{"courseid":2,"grade":"-","rawgrade":null},{"courseid":3,"grade":90,"rawgrade":""}],"warnings":[]}
            """);

            var grades = await TestData.Client(handler).GetCourseGradesAsync();

            Assert.Equal([85.5, null, null], grades.Select(g => g.RawGrade));
            Assert.Equal(["85.00", "-", "90"], grades.Select(g => g.Grade));
        }

        [Fact]
        public async Task User_id_is_fetched_once()
        {
            var handler = new FakeHandler(r => FakeHandler.JsonResponse(
                r.Function == "core_webservice_get_site_info" ? """{"userid":99}""" : "[]"));
            var client = TestData.Client(handler);

            await client.GetCoursesAsync();
            await client.GetCoursesAsync();

            Assert.Single(handler.Requests, r => r.Function == "core_webservice_get_site_info");
            Assert.All(handler.Requests.Where(r => r.Function == "core_enrol_get_users_courses"),
                r => Assert.Equal("99", r.Form["userid"]));
        }

        [Fact]
        public async Task Action_events_are_paged_with_aftereventid()
        {
            static string Page(int firstId, int count)
            {
                var events = Enumerable.Range(firstId, count).Select(id => $$"""{"id":{{id}},"name":"e","timesort":1700000100}""");
                return $$"""{"events":[{{string.Join(",", events)}}],"lastid":{{firstId + count - 1}}}""";
            }

            var handler = new FakeHandler(r => FakeHandler.JsonResponse(
                r.Form.TryGetValue("aftereventid", out var after) && after == "50" ? Page(51, 3) : Page(1, 50)));

            var events = await TestData.Client(handler).GetActionEventsAsync(From, From.AddDays(14));

            Assert.Equal(Enumerable.Range(1, 53).Select(i => (long)i), events.Select(e => e.Id));
            Assert.Equal(2, handler.Requests.Count);
            Assert.Equal("1700000000", handler.Requests[0].Form["timesortfrom"]);
        }

        [Fact]
        public async Task Inaccessible_course_warning_becomes_an_error()
        {
            var handler = FakeHandler.Json(
                """{"courses":[],"warnings":[{"item":"course","itemid":5,"warningcode":"2","message":"User is not enrolled"}]}""");

            var e = await Assert.ThrowsAsync<MoodleException>(() => TestData.Client(handler).GetAssignmentsAsync(5));

            Assert.Equal("User is not enrolled", e.Message);
            Assert.Equal("5", handler.Requests[0].Form["courseids[0]"]);
        }
    }
}
