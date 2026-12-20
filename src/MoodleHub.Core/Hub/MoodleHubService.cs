using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <summary>What a student wants to know, from all instances at once or from one course.</summary>
    public class MoodleHubService
    {
        private readonly MoodleClientFactory _clientFactory;
        private readonly CourseContentCache _contentCache;
        private readonly InstanceRunner _runner;

        public MoodleHubService(MoodleClientFactory clientFactory, CourseContentCache contentCache, InstanceRunner runner)
        {
            _clientFactory = clientFactory;
            _contentCache = contentCache;
            _runner = runner;
        }

        public async Task<HubResult<HubCourse>> GetCoursesAsync(CancellationToken ct = default)
            => await _runner.QueryAsync<HubCourse>(async client =>
            {
                var courses = await client.GetCoursesAsync(ct);
                return courses
                    .Select(x => ToHubCourse(client, x))
                    .OrderBy(x => x.FullName, StringComparer.CurrentCultureIgnoreCase);
            }, ct);

        public async Task<HubResult<HubDeadline>> GetDeadlinesAsync(
            DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
        {
            var result = await _runner.QueryAsync<HubDeadline>(async client =>
            {
                var events = await client.GetActionEventsAsync(from, to, ct);
                return events.Where(x => x.TimeSort != null).Select(x => ToHubDeadline(client, x));
            }, ct);

            return result with { Items = result.Items.OrderBy(x => x.Due).ToList() };
        }

        public async Task<HubResult<HubGrade>> GetGradesAsync(CancellationToken ct = default)
            => await _runner.QueryAsync<HubGrade>(async client =>
            {
                // The grade report has no course names
                var courses = await client.GetCoursesAsync(ct);
                var names = courses.ToDictionary(x => x.Id, x => HtmlText.Decode(x.FullName));

                var grades = await client.GetCourseGradesAsync(ct);
                return grades.Select(x => new HubGrade(
                    client.Name, x.CourseId, names.GetValueOrDefault(x.CourseId), x.Grade, x.RawGrade));
            }, ct);

        /// <summary>Finds modules and files by name. A single broken course does not hide the results of the others.</summary>
        public async Task<HubResult<MaterialMatch>> SearchMaterialsAsync(string query, CancellationToken ct = default)
            => await _runner.QueryPartsAsync(async client =>
            {
                var courses = await client.GetCoursesAsync(ct);
                var results = await Task.WhenAll(courses.Select(x => SearchCourseAsync(client, x, query, ct)));
                return HubResult<MaterialMatch>.Combine(results);
            }, ct);

        public async Task<IReadOnlyList<CourseSection>> GetCourseContentsAsync(
            string instance, long courseId, bool refresh = false, CancellationToken ct = default)
            => await _contentCache.GetAsync(_clientFactory.Get(instance), courseId, refresh, ct);

        public async Task<IReadOnlyList<GradeItem>> GetCourseGradesAsync(
            string instance, long courseId, CancellationToken ct = default)
            => await _clientFactory.Get(instance).GetGradeItemsAsync(courseId, ct);

        public async Task<IReadOnlyList<AssignmentOverview>> GetAssignmentsAsync(
            string instance, long courseId, CancellationToken ct = default)
        {
            var client = _clientFactory.Get(instance);
            var assignments = await client.GetAssignmentsAsync(courseId, ct);
            return await Task.WhenAll(assignments.Select(x => GetOverviewAsync(client, x, ct)));
        }

        public async Task<IReadOnlyList<ForumDiscussion>> GetDiscussionsAsync(
            string instance, long forumId, CancellationToken ct = default)
            => await _clientFactory.Get(instance).GetDiscussionsAsync(forumId, ct);

        public async Task<IReadOnlyList<ForumPost>> GetPostsAsync(
            string instance, long discussionId, CancellationToken ct = default)
            => await _clientFactory.Get(instance).GetPostsAsync(discussionId, ct);

        /// <summary>Publishes a reply, everybody in the forum can read it.</summary>
        /// <param name="message">Plain text.</param>
        public async Task ReplyAsync(string instance, long postId, string subject, string message, CancellationToken ct = default)
            => await _clientFactory.Get(instance).AddReplyAsync(postId, subject, HtmlText.Encode(message), ct);

        public async Task<AssignmentOverview> GetAssignmentAsync(
            string instance, long courseId, long assignmentId, CancellationToken ct = default)
        {
            var client = _clientFactory.Get(instance);
            return await GetOverviewAsync(client, await client.GetAssignmentAsync(courseId, assignmentId, ct), ct);
        }

        /// <summary>Submits the files instead of those submitted before. The user must have confirmed it.</summary>
        public async Task SubmitFilesAsync(
            string instance, long courseId, long assignmentId, IReadOnlyList<SubmissionFile> files, bool acceptStatement, CancellationToken ct = default)
            => await new SubmissionSender(_clientFactory.Get(instance)).SendAsync(courseId, assignmentId, files, acceptStatement, ct);

        public async Task<MoodleFile> DownloadAsync(string instance, string fileUrl, CancellationToken ct = default)
            => await _clientFactory.Get(instance).DownloadAsync(fileUrl, ct);

        private async Task<HubResult<MaterialMatch>> SearchCourseAsync(
            MoodleClient client, Course course, string query, CancellationToken ct)
        {
            try
            {
                var sections = await _contentCache.GetAsync(client, course.Id, refresh: false, ct);
                return new HubResult<MaterialMatch>(MaterialFinder.Find(client.Name, course, sections, query), []);
            }
            catch (MoodleException e) when (e is not MoodleInvalidTokenException)
            {
                var error = _runner.ToError(client, e) with { CourseId = course.Id };
                return new HubResult<MaterialMatch>([], [error]);
            }
        }

        private static async Task<AssignmentOverview> GetOverviewAsync(MoodleClient client, Assignment assignment, CancellationToken ct)
        {
            try
            {
                var status = await client.GetSubmissionStatusAsync(assignment.Id, ct);
                return new AssignmentOverview(assignment, status, null);
            }
            catch (MoodleException e) when (e is not MoodleInvalidTokenException)
            {
                return new AssignmentOverview(assignment, null, e.Message);
            }
        }

        private static HubCourse ToHubCourse(MoodleClient client, Course course)
            => new HubCourse(
                client.Name,
                course.Id,
                HtmlText.Decode(course.ShortName),
                HtmlText.Decode(course.FullName),
                course.Visible != 0,
                course.Progress,
                course.StartDate,
                course.EndDate,
                course.LastAccess,
                new Uri(client.Instance.BaseUri, $"course/view.php?id={course.Id}").AbsoluteUri);

        private static HubDeadline ToHubDeadline(MoodleClient client, CalendarEvent calendarEvent)
            => new HubDeadline(
                client.Name,
                calendarEvent.Id,
                HtmlText.Decode(calendarEvent.ActivityName ?? calendarEvent.Name),
                calendarEvent.TimeSort!.Value,
                calendarEvent.Course?.Id,
                HtmlText.Decode(calendarEvent.Course?.FullName ?? ""),
                calendarEvent.ModuleName,
                calendarEvent.Instance,
                calendarEvent.Action?.Name,
                calendarEvent.Action?.Url ?? calendarEvent.Url);
    }
}
