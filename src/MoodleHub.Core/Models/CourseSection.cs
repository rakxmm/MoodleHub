namespace MoodleHub.Core.Models
{
    public record CourseSection
    {
        public long Id { get; init; }
        public string Name { get; init; } = "";
        public int Section { get; init; }
        public int Visible { get; init; }
        /// <summary>Null when Moodle did not say.</summary>
        public bool? UserVisible { get; init; }
        public string? Summary { get; init; }
        public IReadOnlyList<CourseModule> Modules { get; init; } = [];
    }
}
