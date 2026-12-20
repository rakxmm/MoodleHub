using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Tests;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    /// <summary>Assignments and forums open in the app wherever the user clicks on them, never in the browser.</summary>
    public class ActivityPageTests
    {
        private readonly FakeHandler _handler;
        private string _newPost = "";
        private readonly ShellViewModel _shell;

        public ActivityPageTests()
        {
            _handler = new FakeHandler(Respond);
            var services = new ServiceCollection();
            services.AddMoodleHubCore();
            services.AddMoodleHubDesktop(Path.Combine(Path.GetTempPath(), "moodlehub-missing"), Path.GetTempPath());
            services.Configure<MoodleOptions>(x => x.Instances = [new MoodleInstance { Name = "a", BaseUrl = "https://a.test" }]);
            services.AddSingleton<ITokenStore>(new FakeTokenStore("a"));
            services.AddSingleton<IInstanceStore>(new FakeInstanceStore());
            services.AddSingleton<IHttpClientFactory>(_handler);
            _shell = services.BuildServiceProvider().GetRequiredService<ShellViewModel>();
        }

        private async Task<AssignmentViewModel> GetOpenedAsync()
        {
            var page = Assert.IsType<AssignmentViewModel>(_shell.Current);
            await page.LoadAsync(restart: true);
            Assert.Null(page.Notice);
            Assert.Equal("Project", page.Title);
            return page;
        }

        [Fact]
        public async Task Opens_from_a_deadline()
        {
            await _shell.StartAsync();
            var overview = Assert.IsType<OverviewViewModel>(_shell.Current);

            Assert.Single(overview.Rows).OpenCommand.Execute(null);

            var page = await GetOpenedAsync();
            Assert.Same(_shell.Catalog.Courses[0], page.Course);
            Assert.True(page.Course.IsSelected);
        }

        [Fact]
        public async Task Opens_from_the_contents_and_the_list_as_the_same_page()
        {
            await _shell.StartAsync();
            _shell.OpenCourse(_shell.Catalog.Courses[0]);
            var course = Assert.IsType<CourseViewModel>(_shell.Current);

            await course.Contents.Rows[0].Items[0].OpenCommand.ExecuteAsync(null);
            var fromContents = await GetOpenedAsync();

            await course.Assignments.LoadAsync(default);
            Assert.Single(course.Assignments.Rows).OpenCommand.Execute(null);

            Assert.Same(fromContents, await GetOpenedAsync());
        }

        [Fact]
        public async Task Shows_the_description_the_files_and_the_submission()
        {
            await _shell.StartAsync();
            Assert.IsType<OverviewViewModel>(_shell.Current).Rows[0].OpenCommand.Execute(null);

            var details = (await GetOpenedAsync()).Details!;

            Assert.Equal("Write a program\n• in C#", string.Concat(details.Description.Select(x => x.Text)));
            Assert.Equal("data.zip", Assert.Single(details.Attachments).Title);
            Assert.Equal("old.pdf", Assert.Single(details.SubmittedFiles).Title);
            Assert.NotNull(details.Submission);
            Assert.Equal("", details.Hint);
        }

        [Fact]
        public async Task Returns_to_the_assignments_of_the_course()
        {
            await _shell.StartAsync();
            Assert.IsType<OverviewViewModel>(_shell.Current).Rows[0].OpenCommand.Execute(null);

            (await GetOpenedAsync()).GoBackCommand.Execute(null);

            Assert.Equal((int)CourseTab.Assignments, Assert.IsType<CourseViewModel>(_shell.Current).TabIndex);
        }

        [Fact]
        public async Task Forum_opens_with_its_discussions_and_posts()
        {
            await _shell.StartAsync();
            _shell.OpenCourse(_shell.Catalog.Courses[0]);
            await Assert.IsType<CourseViewModel>(_shell.Current).Contents.Rows[0].Items[1].OpenCommand.ExecuteAsync(null);

            var forum = Assert.IsType<ForumViewModel>(_shell.Current);
            await forum.LoadAsync(restart: true);
            Assert.Equal("News", forum.Title);
            Assert.Single(forum.Rows).OpenCommand.Execute(null);

            var discussion = Assert.IsType<DiscussionViewModel>(_shell.Current);
            await discussion.LoadAsync(restart: true);
            Assert.Equal("Exam", discussion.Title);

            // Post 3 replies to post 1, the parent of post 5 is not visible
            Assert.Equal(["1", "3", "4", "2", "5"], discussion.Rows.Select(x => x.Author));
            Assert.Equal([0, 28, 56, 28, 0], discussion.Rows.Select(x => x.Indent));

            // A new post of somebody else does not delete what the user is writing
            Assert.Null(discussion.Rows[1].Reply);
            discussion.Rows[0].Reply!.Message = "I think";
            _newPost = """,{"id":6,"parentid":1,"author":{"fullname":"6"}}""";
            await discussion.LoadAsync();
            Assert.Equal(6, discussion.Rows.Count);
            Assert.Equal("I think", discussion.Rows[0].Reply!.Message);

            discussion.GoBackCommand.Execute(null);
            Assert.Same(forum, _shell.Current);
        }

        private HttpResponseMessage Respond(RecordedRequest request)
            => FakeHandler.JsonResponse(request.Function switch
            {
                "core_webservice_get_site_info" => """{"userid":1}""",
                "core_enrol_get_users_courses" => """[{"id":5,"fullname":"A"}]""",
                "core_calendar_get_action_events_by_timesort" => $$"""
                    {"events":[{"id":1,"name":"Project","modulename":"assign","instance":9,"course":{"id":5,"fullname":"A"},
                      "timesort":{{DateTimeOffset.UtcNow.AddDays(3).ToUnixTimeSeconds()}},"url":"https://a.test/mod/assign/view.php?id=19"}]}
                    """,
                "mod_assign_get_assignments" => """
                    {"courses":[{"id":5,"assignments":[{"id":9,"cmid":19,"name":"Project","intro":"<p>Write a\n program</p><ul><li>in <b>C#</b></li></ul>",
                      "introattachments":[{"filename":"data.zip","fileurl":"https://a.test/webservice/pluginfile.php/1/data.zip","filesize":5}],
                      "configs":[{"plugin":"file","subtype":"assignsubmission","name":"enabled","value":"1"}]}]}]}
                    """,
                "mod_assign_get_submission_status" => """
                    {"lastattempt":{"canedit":true,"submission":{"id":1,"status":"submitted","plugins":[{"type":"file","fileareas":[{"area":"submission_files",
                      "files":[{"filename":"old.pdf","fileurl":"https://a.test/webservice/pluginfile.php/1/old.pdf","filesize":5}]}]}]}} }
                    """,
                "mod_forum_get_forum_discussions" => """{"discussions":[{"id":1,"discussion":30,"name":"Exam","userfullname":"Teacher","created":1700000000}]}""",
                "mod_forum_get_discussion_posts" => $$"""
                    {"posts":[{"id":1,"author":{"fullname":"1"},"capabilities":{"reply":true} },{"id":3,"parentid":1,"author":{"fullname":"3"} },{"id":2,"parentid":1,"author":{"fullname":"2"} },
                      {"id":4,"parentid":3,"author":{"fullname":"4"} },{"id":5,"parentid":99,"author":{"fullname":"5"} }{{_newPost}}]}
                    """,
                _ => """
                    [{"id":1,"name":"Week 1","modules":[
                      {"id":19,"instance":9,"name":"Project","modname":"assign","url":"https://a.test/mod/assign/view.php?id=19"},
                      {"id":20,"instance":9,"name":"News","modname":"forum","url":"https://a.test/mod/forum/view.php?id=20"}]}]
                    """,
            });
    }
}
