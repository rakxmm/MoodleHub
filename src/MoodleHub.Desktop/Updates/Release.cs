using System.Text.Json.Serialization;

namespace MoodleHub.Desktop.Updates
{
    /// <summary>A release as the GitHub API describes it.</summary>
    public record Release(
        [property: JsonPropertyName("tag_name")] string Tag,
        [property: JsonPropertyName("assets")] IReadOnlyList<ReleaseAsset> Assets)
    {
        /// <summary>Null when the tag is not a version like v1.2.3.</summary>
        [JsonIgnore]
        public Version? Version => Version.TryParse(Tag.TrimStart('v'), out var version) ? version : null;
    }
}
