namespace MoodleHub.Core.Hub
{
    /// <param name="CourseId">Set when only this course failed and the rest of the instance is fine.</param>
    public record HubError(string Instance, string Code, string Message, bool LoginRequired, long? CourseId = null);
}
