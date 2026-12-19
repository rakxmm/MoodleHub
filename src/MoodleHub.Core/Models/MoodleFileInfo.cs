namespace MoodleHub.Core.Models
{
    public record MoodleFileInfo
    {
        public string? FileName { get; init; }
        public string? FileUrl { get; init; }
        public long FileSize { get; init; }
        public string? MimeType { get; init; }
    }
}
