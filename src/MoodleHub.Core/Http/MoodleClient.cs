using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Http
{
    /// <summary>The web service functions MoodleHub uses, one method for each.</summary>
    public class MoodleClient : BaseMoodleClient
    {
        private const int EventPageSize = 50; // Moodle's own maximum
        private const int MaxEventPages = 100;

        private CachedSiteInfo? _siteInfo;

        public MoodleClient(
            MoodleInstance instance, IHttpClientFactory httpClientFactory, ITokenStore tokenStore, int maxParallelRequests)
            : base(instance, httpClientFactory, tokenStore, maxParallelRequests)
        {
        }

        /// <summary>Site info of the logged-in user; cached for as long as the token stays the same.</summary>
        public async Task<SiteInfo> GetSiteInfoAsync(bool refresh = false, CancellationToken ct = default)
        {
            var token = await GetTokenAsync(ct);
            var cached = _siteInfo;
            if (!refresh && cached != null && cached.Token == token)
                return cached.Info;

            var info = await CallAsync<SiteInfo>("core_webservice_get_site_info", [], ct);
            _siteInfo = new CachedSiteInfo(token, info);
            return info;
        }

        public async Task<IReadOnlyList<Course>> GetCoursesAsync(CancellationToken ct = default)
        {
            var site = await GetSiteInfoAsync(ct: ct);
            return await CallAsync<List<Course>>("core_enrol_get_users_courses", new()
            {
                ["userid"] = site.UserId,
                ["returnusercount"] = false,
            }, ct);
        }

        public async Task<IReadOnlyList<CourseSection>> GetCourseContentsAsync(long courseId, CancellationToken ct = default)
            => await CallAsync<List<CourseSection>>("core_course_get_contents", new() { ["courseid"] = courseId }, ct);

        /// <summary>All action events (deadlines) in the given time range, across all result pages.</summary>
        public async Task<IReadOnlyList<CalendarEvent>> GetActionEventsAsync(
            DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
        {
            var events = new List<CalendarEvent>();
            long? lastId = null;

            for (var page = 0; page < MaxEventPages; page++)
            {
                var response = await CallAsync<CalendarEventPage>("core_calendar_get_action_events_by_timesort", new()
                {
                    ["timesortfrom"] = from,
                    ["timesortto"] = to,
                    ["aftereventid"] = lastId,
                    ["limitnum"] = EventPageSize,
                }, ct);
                events.AddRange(response.Events);

                var isLastPage = response.Events.Count < EventPageSize;
                if (isLastPage || response.LastId == null || response.LastId == lastId)
                    break;

                lastId = response.LastId;
            }

            return events;
        }

        public async Task<IReadOnlyList<Assignment>> GetAssignmentsAsync(long courseId, CancellationToken ct = default)
        {
            var response = await CallAsync<AssignmentsResponse>("mod_assign_get_assignments", new()
            {
                ["courseids"] = new[] { courseId },
            }, ct);

            // An inaccessible course is reported as a warning, not as an exception
            var warning = response.Warnings.FirstOrDefault();
            if (response.Courses.Count == 0 && warning != null)
                throw new MoodleException(Name, warning.WarningCode, warning.Message);

            return response.Courses.SelectMany(x => x.Assignments).ToList();
        }

        public async Task<SubmissionStatus> GetSubmissionStatusAsync(long assignmentId, CancellationToken ct = default)
            => await CallAsync<SubmissionStatus>("mod_assign_get_submission_status", new() { ["assignid"] = assignmentId }, ct);

        public async Task<IReadOnlyList<CourseGrade>> GetCourseGradesAsync(CancellationToken ct = default)
        {
            var response = await CallAsync<CourseGradesResponse>("gradereport_overview_get_course_grades", [], ct);
            return response.Grades;
        }

        public async Task<IReadOnlyList<GradeItem>> GetGradeItemsAsync(long courseId, CancellationToken ct = default)
        {
            var site = await GetSiteInfoAsync(ct: ct);
            var response = await CallAsync<GradeItemsResponse>("gradereport_user_get_grade_items", new()
            {
                ["courseid"] = courseId,
                ["userid"] = site.UserId,
            }, ct);
            return response.UserGrades.SelectMany(x => x.GradeItems).ToList();
        }

        private record CachedSiteInfo(string Token, SiteInfo Info);

        private record AssignmentsResponse
        {
            public IReadOnlyList<CourseAssignments> Courses { get; init; } = [];
            public IReadOnlyList<Warning> Warnings { get; init; } = [];
        }

        private record CourseAssignments
        {
            public IReadOnlyList<Assignment> Assignments { get; init; } = [];
        }

        private record Warning
        {
            public string WarningCode { get; init; } = MoodleErrorCodes.Unexpected;
            public string Message { get; init; } = "The course is not accessible.";
        }

        private record CourseGradesResponse
        {
            public IReadOnlyList<CourseGrade> Grades { get; init; } = [];
        }

        private record GradeItemsResponse
        {
            public IReadOnlyList<UserGrades> UserGrades { get; init; } = [];
        }

        private record UserGrades
        {
            public IReadOnlyList<GradeItem> GradeItems { get; init; } = [];
        }
    }
}
