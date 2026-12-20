namespace MoodleHub.Core.Models
{
    /// <summary>The submitted content of one type: files, online text...</summary>
    public record SubmissionPlugin
    {
        public string Type { get; init; } = "";
        public IReadOnlyList<SubmissionFileArea> FileAreas { get; init; } = [];
        public IReadOnlyList<SubmissionText> EditorFields { get; init; } = [];
    }
}
