namespace MoodleHub.Core.Models
{
    public record Assignment
    {
        public long Id { get; init; }
        public long CmId { get; init; }
        public long Course { get; init; }
        public string Name { get; init; } = "";
        public string? Intro { get; init; }
        public bool NoSubmissions { get; init; }
        public DateTimeOffset? AllowSubmissionsFromDate { get; init; }
        public DateTimeOffset? DueDate { get; init; }
        public DateTimeOffset? CutoffDate { get; init; }
        public IReadOnlyList<MoodleFileInfo> IntroAttachments { get; init; } = [];
        public bool SubmissionDrafts { get; init; }
        public bool TeamSubmission { get; init; }
        public bool RequireSubmissionStatement { get; init; }
        public string? SubmissionStatement { get; init; }
        public IReadOnlyList<AssignmentConfig> Configs { get; init; } = [];
    }
}
