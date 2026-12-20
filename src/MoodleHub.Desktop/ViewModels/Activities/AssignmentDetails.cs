using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <param name="Submission">Null when files cannot be submitted from the app.</param>
    /// <param name="Hint">Why there is no submission.</param>
    public record AssignmentDetails(
        AssignmentRow Summary,
        IReadOnlyList<TextPart> Description,
        IReadOnlyList<ContentItem> Attachments,
        IReadOnlyList<ContentItem> SubmittedFiles,
        SubmissionViewModel? Submission,
        string Hint);
}
