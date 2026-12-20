namespace MoodleHub.Core.Models
{
    public record Submission
    {
        public long Id { get; init; }
        public int AttemptNumber { get; init; }
        public string? Status { get; init; }
        public DateTimeOffset? TimeCreated { get; init; }
        public DateTimeOffset? TimeModified { get; init; }
        public IReadOnlyList<SubmissionPlugin> Plugins { get; init; } = [];
    }
}
