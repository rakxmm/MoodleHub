namespace MoodleHub.Core.Models
{
    public record SubmissionFileArea
    {
        public IReadOnlyList<MoodleFileInfo> Files { get; init; } = [];
    }
}
