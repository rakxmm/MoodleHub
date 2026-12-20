using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class AssignmentRow
    {
        private const string SubmittedStatus = "submitted";

        public AssignmentRow(AssignmentOverview overview, Action? open = null)
        {
            var assignment = overview.Assignment;
            var attempt = overview.Status?.LastAttempt;
            var status = attempt?.Current?.Status;
            var due = attempt?.ExtensionDueDate ?? assignment.DueDate;

            Name = Text.FromHtml(assignment.Name);
            Detail = due == null ? Strings.Current.NoDueDate : Strings.Current.Due(Text.DateAndTime(due.Value));
            Status = GetStatusText(overview, status);
            Grade = Text.FromHtml(overview.Status?.Feedback?.GradeForDisplay);
            IsDone = status == SubmittedStatus;
            IsOverdue = due < DateTimeOffset.Now;
            IsLate = IsOverdue && !IsDone && !assignment.NoSubmissions && overview.Status != null;
            OpenCommand = new RelayCommand(() => open?.Invoke());
        }

        public string Name { get; }

        public string Detail { get; }

        public string Status { get; }

        public string Grade { get; }

        public bool IsDone { get; }

        public bool IsOverdue { get; }

        public bool IsLate { get; }

        [JsonIgnore]
        public IRelayCommand OpenCommand { get; }

        private static string GetStatusText(AssignmentOverview overview, string? status)
        {
            if (overview.Status == null)
                return Strings.Current.StatusUnknown;

            if (overview.Assignment.NoSubmissions)
                return Strings.Current.NoSubmission;

            return status switch
            {
                SubmittedStatus => Strings.Current.Submitted,
                "draft" => Strings.Current.Draft,
                "reopened" => Strings.Current.Reopened,
                _ => Strings.Current.NotSubmitted,
            };
        }
    }
}
