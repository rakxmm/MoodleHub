namespace MoodleHub.Core.Models
{
    public record CalendarEventAction
    {
        public string? Name { get; init; }
        public string? Url { get; init; }
        public bool Actionable { get; init; }
    }
}
