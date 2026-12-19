namespace MoodleHub.Core.Models
{
    public record SiteInfo
    {
        public long UserId { get; init; }
        public string? UserName { get; init; }
        public string? FullName { get; init; }
        public string? SiteName { get; init; }
        public string? SiteUrl { get; init; }
        public string? Lang { get; init; }
        public string? Release { get; init; }
        public string? Version { get; init; }
    }
}
