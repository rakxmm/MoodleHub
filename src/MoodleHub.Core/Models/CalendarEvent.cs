namespace MoodleHub.Core.Models
{
    public record CalendarEvent
    {
        public long Id { get; init; }
        public string Name { get; init; } = "";
        public string? ActivityName { get; init; }
        public string? ModuleName { get; init; }
        /// <summary>Id of the activity, 0 when the event does not belong to one.</summary>
        public long Instance { get; init; }
        public string? EventType { get; init; }
        public DateTimeOffset? TimeSort { get; init; }
        public string? Url { get; init; }
        public CalendarEventCourse? Course { get; init; }
        public CalendarEventAction? Action { get; init; }
    }
}
