namespace MoodleHub.Core.Hub
{
    public record HubGrade(
        string Instance,
        long CourseId,
        string? CourseName,
        string? Grade,
        double? RawGrade) : IHubItem;
}
