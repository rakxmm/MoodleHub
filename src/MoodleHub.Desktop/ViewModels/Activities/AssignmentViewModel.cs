using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One assignment: what to do, its files and the submission.</summary>
    public partial class AssignmentViewModel : ActivityViewModel
    {
        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;
        private readonly ChangeDetector _changes = new();

        [ObservableProperty]
        private AssignmentDetails? _details;

        public AssignmentViewModel(MoodleHubService hub, ContentItemFactory itemFactory, ActivityLink link, INavigator navigator)
            : base(link, navigator)
        {
            _hub = hub;
            _itemFactory = itemFactory;
        }

        protected override CourseTab BackTab => CourseTab.Assignments;

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            var overview = await BackgroundQuery.RunAsync(
                () => _hub.GetAssignmentAsync(Course.Instance, Course.Id, Link.Id, ct), ct);

            // Files the user has chosen but not submitted yet stay there when nothing has changed
            var summary = new AssignmentRow(overview);
            if (_changes.IsNew(new { overview, summary }))
                Details = CreateDetails(overview, summary);

            return null;
        }

        private AssignmentDetails CreateDetails(AssignmentOverview overview, AssignmentRow summary)
        {
            var assignment = overview.Assignment;
            var rules = new SubmissionRules(assignment, overview.Status);
            var submission = rules.CanSubmitFiles ? CreateSubmission(rules, assignment.SubmissionStatement, summary.IsOverdue) : null;
            var needsHint = submission == null && !summary.IsDone && !assignment.NoSubmissions;

            return new AssignmentDetails(
                summary,
                RichText.FromHtml(assignment.Intro),
                _itemFactory.CreateFiles(Course.Instance, assignment.IntroAttachments),
                _itemFactory.CreateFiles(Course.Instance, rules.CurrentFiles),
                submission,
                needsHint ? Strings.Current.SubmissionNotPossible : "");
        }

        private SubmissionViewModel CreateSubmission(SubmissionRules rules, string? statement, bool isOverdue)
            => new SubmissionViewModel(
                rules,
                GetWarning(rules, statement, isOverdue),
                files => _hub.SubmitFilesAsync(Course.Instance, Course.Id, Link.Id, files, acceptStatement: rules.NeedsStatement),
                () => LoadAsync(refresh: true));

        private static string GetWarning(SubmissionRules rules, string? statement, bool isOverdue)
        {
            var lines = new List<string>();
            if (rules.CurrentFiles.Count > 0)
                lines.Add(Strings.Current.ReplacesFiles(string.Join(", ", rules.CurrentFiles.Select(x => x.FileName))));

            if (rules.IsFinal)
                lines.Add(Strings.Current.SubmissionIsFinal);

            if (rules.IsForGroup)
                lines.Add(Strings.Current.SubmissionForGroup);

            if (isOverdue)
                lines.Add(Strings.Current.SubmissionIsLate);

            if (rules.NeedsStatement)
                lines.Add(Strings.Current.SubmissionStatement(Text.FromHtml(statement)));

            return string.Join('\n', lines);
        }
    }
}
