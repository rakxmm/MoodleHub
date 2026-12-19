namespace MoodleHub.Core.Models
{
    public record SubmissionStatus
    {
        public SubmissionAttempt? LastAttempt { get; init; }
        public SubmissionFeedback? Feedback { get; init; }
    }
}
