namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One graded item inside a course.</summary>
    public record GradeItemRow(string Name, string Feedback, string Grade, bool IsTotal);
}
