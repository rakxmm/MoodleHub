namespace MoodleHub.Core.Models
{
    public record CourseModule
    {
        public long Id { get; init; }
        public long Instance { get; init; }
        public string Name { get; init; } = "";
        public string ModName { get; init; } = "";
        public string? Url { get; init; }
        public int Visible { get; init; }
        /// <summary>Null when Moodle did not say.</summary>
        public bool? UserVisible { get; init; }
        public string? Description { get; init; }
        public IReadOnlyList<ModuleContent> Contents { get; init; } = [];
    }
}
