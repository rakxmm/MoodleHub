namespace MoodleHub.Core.Models
{
    /// <summary>What the user may do with a post.</summary>
    public record ForumPostCapabilities
    {
        public bool Reply { get; init; }
    }
}
