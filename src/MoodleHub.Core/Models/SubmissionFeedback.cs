namespace MoodleHub.Core.Models
{
    public record SubmissionFeedback
    {
        public string? GradeForDisplay { get; init; }
        public DateTimeOffset? GradedDate { get; init; }
    }
}
