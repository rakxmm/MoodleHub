namespace MoodleHub.Core.Hub
{
    public record HubCourse(
        string Instance,
        long Id,
        string ShortName,
        string FullName,
        bool Visible,
        double? Progress,
        DateTimeOffset? StartDate,
        DateTimeOffset? EndDate,
        DateTimeOffset? LastAccess,
        string Url) : IHubItem;
}
