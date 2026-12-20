using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <param name="Indent">Replies are moved to the right of the post they belong to.</param>
    /// <param name="Reply">Null when the user may not reply.</param>
    public record PostRow(string Author, string Time, IReadOnlyList<TextPart> Body, IReadOnlyList<ContentItem> Attachments, double Indent, ReplyViewModel? Reply);
}
