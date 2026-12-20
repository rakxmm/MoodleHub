using System.Text.Json.Serialization;

namespace MoodleHub.Core.Models
{
    public record ForumDiscussion
    {
        /// <summary>Moodle's "id" in this list is the first post, not the discussion.</summary>
        [JsonPropertyName("discussion")]
        public long Id { get; init; }

        public string Name { get; init; } = "";
        public string? UserFullName { get; init; }
        public DateTimeOffset? Created { get; init; }
        public DateTimeOffset? TimeModified { get; init; }
        public int NumReplies { get; init; }
        public bool Pinned { get; init; }
        public bool Locked { get; init; }
    }
}
