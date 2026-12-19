using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class CourseAssignments : DataCoursePart<AssignmentOverview, AssignmentRow>
    {
        private const string Submitted = "submitted";

        private readonly MoodleHubService _hub;

        public CourseAssignments(MoodleHubService hub, CourseLink course) : base(course)
        {
            _hub = hub;
        }

        public override string EmptyText => "Tento kurz nemá žiadne zadania.";

        protected override async Task<IReadOnlyList<AssignmentOverview>> GetDataAsync(CancellationToken ct)
            => await _hub.GetAssignmentsAsync(Course.Instance, Course.Id, ct);

        protected override IReadOnlyList<AssignmentRow> ToRows(IReadOnlyList<AssignmentOverview> data)
            => data.OrderBy(x => x.Assignment.DueDate ?? DateTimeOffset.MaxValue).Select(ToRow).ToList();

        private AssignmentRow ToRow(AssignmentOverview overview)
        {
            var assignment = overview.Assignment;
            var attempt = overview.Status?.LastAttempt;
            var due = attempt?.ExtensionDueDate ?? assignment.DueDate;
            var submission = attempt?.TeamSubmission ?? attempt?.Submission;

            var isDone = submission?.Status == Submitted;
            var canBeLate = overview.Status != null && !assignment.NoSubmissions && !isDone;

            return new AssignmentRow(
                Text.FromHtml(assignment.Name),
                due == null ? "Bez termínu" : $"Termín: {Text.DateAndTime(due.Value)}",
                GetStatusText(overview, submission?.Status),
                Text.FromHtml(overview.Status?.Feedback?.GradeForDisplay),
                isDone,
                canBeLate && due < DateTimeOffset.Now,
                new RelayCommand(() => Browser.Open(GetUrl(assignment.CmId))));
        }

        private static string GetStatusText(AssignmentOverview overview, string? submissionStatus)
        {
            if (overview.Status == null)
                return "Stav neznámy";

            if (overview.Assignment.NoSubmissions)
                return "Bez odovzdania";

            return submissionStatus switch
            {
                Submitted => "Odovzdané",
                "draft" => "Rozpísané",
                "reopened" => "Znovu otvorené",
                _ => "Neodovzdané",
            };
        }

        // The course is at {base}/course/view.php
        private string? GetUrl(long moduleId)
            => Course.Url == null ? null : new Uri(new Uri(Course.Url), $"../mod/assign/view.php?id={moduleId}").AbsoluteUri;
    }
}
