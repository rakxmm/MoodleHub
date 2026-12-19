namespace MoodleHub.Core.Models
{
    public record SubmissionAttempt
    {
        public Submission? Submission { get; init; }
        public Submission? TeamSubmission { get; init; }
        public bool SubmissionsEnabled { get; init; }
        public bool Locked { get; init; }
        public bool Graded { get; init; }
        public bool CanEdit { get; init; }
        public bool CanSubmit { get; init; }
        public DateTimeOffset? ExtensionDueDate { get; init; }
        public string? GradingStatus { get; init; }
    }
}
