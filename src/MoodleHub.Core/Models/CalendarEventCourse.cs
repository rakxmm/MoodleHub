namespace MoodleHub.Core.Models
{
    public record CalendarEventCourse
    {
        public long Id { get; init; }
        public string FullName { get; init; } = "";
    }
}
