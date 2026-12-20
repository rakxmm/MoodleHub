namespace MoodleHub.Core.Models
{
    /// <summary>A file waiting in the user's draft area.</summary>
    public record UploadedFile
    {
        public long ItemId { get; init; }

        /// <summary>Moodle removes some characters, so it may differ from the original name.</summary>
        public string FileName { get; init; } = "";

        public string? ErrorType { get; init; }
        public string? Error { get; init; }
    }
}
