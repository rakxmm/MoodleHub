using System.Text.Json.Serialization;

namespace MoodleHub.Desktop.Updates
{
    /// <param name="Digest">"sha256:" and the hash GitHub calculated when the file was uploaded.</param>
    public record ReleaseAsset(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("browser_download_url")] string Url,
        [property: JsonPropertyName("digest")] string? Digest);
}
