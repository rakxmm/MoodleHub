using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class CourseAssignments : DataCoursePart<AssignmentOverview, AssignmentRow>
    {
        private readonly MoodleHubService _hub;
        private readonly INavigator _navigator;

        public CourseAssignments(MoodleHubService hub, CourseLink course, INavigator navigator) : base(course)
        {
            _hub = hub;
            _navigator = navigator;
        }

        public override string EmptyText => Strings.Current.NoAssignments;

        protected override async Task<IReadOnlyList<AssignmentOverview>> GetDataAsync(CancellationToken ct)
            => await _hub.GetAssignmentsAsync(Course.Instance, Course.Id, ct);

        protected override IReadOnlyList<AssignmentRow> ToRows(IReadOnlyList<AssignmentOverview> data)
            => data
                .OrderBy(x => x.Assignment.DueDate ?? DateTimeOffset.MaxValue)
                .Select(x => new AssignmentRow(x, () => Open(x)))
                .ToList();

        private void Open(AssignmentOverview overview)
        {
            var assignment = overview.Assignment;
            _navigator.OpenActivity(new ActivityLink(
                Course,
                ActivityTypes.Assignment,
                assignment.Id,
                Text.FromHtml(assignment.Name),
                Course.GetUrl($"mod/assign/view.php?id={assignment.CmId}")));
        }
    }
}
