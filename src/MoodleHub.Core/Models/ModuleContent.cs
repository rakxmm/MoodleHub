namespace MoodleHub.Core.Models
{
    public record ModuleContent
    {
        /// <summary>"file", "url" or "content".</summary>
        public string Type { get; init; } = "";
        public string? FileName { get; init; }
        public string? FilePath { get; init; }
        public long FileSize { get; init; }
        public string? FileUrl { get; init; }
        public string? MimeType { get; init; }
        public DateTimeOffset? TimeModified { get; init; }
    }
}
