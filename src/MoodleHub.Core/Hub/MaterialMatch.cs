using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <param name="Files">All files when the module name matched, otherwise only the matching ones.</param>
    public record MaterialMatch(
        string Instance,
        long CourseId,
        string CourseName,
        string SectionName,
        long ModuleId,
        long ActivityId,
        string ModuleName,
        string ModuleType,
        string? ModuleUrl,
        IReadOnlyList<ModuleContent> Files) : IHubItem;
}
