namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>What is known about an activity before it is opened.</summary>
    /// <param name="Type">Moodle's name, see <see cref="ActivityTypes"/>.</param>
    /// <param name="Url">Its page in Moodle.</param>
    public record ActivityLink(CourseLink Course, string Type, long Id, string Name, string? Url)
    {
        /// <summary>Where the back button leads, null for the course.</summary>
        public ActivityLink? Parent { get; init; }
    }
}
