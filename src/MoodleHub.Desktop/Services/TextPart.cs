namespace MoodleHub.Desktop.Services
{
    /// <summary>A piece of a longer text, it can be clicked when it has an address.</summary>
    public record TextPart(string Text, string? Url = null);
}
