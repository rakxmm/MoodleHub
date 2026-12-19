namespace MoodleHub.Core.Models
{
    public record CalendarEventPage
    {
        public IReadOnlyList<CalendarEvent> Events { get; init; } = [];
        public long? LastId { get; init; }
    }
}
