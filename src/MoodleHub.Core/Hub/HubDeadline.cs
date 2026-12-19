namespace MoodleHub.Core.Hub
{
    public record HubDeadline(
        string Instance,
        long EventId,
        string Name,
        DateTimeOffset Due,
        long? CourseId,
        string? CourseName,
        string? ModuleName,
        string? Action,
        string? Url) : IHubItem;
}
