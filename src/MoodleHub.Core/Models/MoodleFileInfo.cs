namespace MoodleHub.Core.Models
{
    public record MoodleFileInfo
    {
        public string? FileName { get; init; }
        public string? FileUrl { get; init; }

        /// <summary>Forums send this instead of FileUrl, the address is for a browser.</summary>
        public string? Url { get; init; }

        public long FileSize { get; init; }
        public string? MimeType { get; init; }
        public DateTimeOffset? TimeModified { get; init; }
    }
}
