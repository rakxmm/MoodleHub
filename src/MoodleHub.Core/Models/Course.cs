namespace MoodleHub.Core.Models
{
    public record Course
    {
        public long Id { get; init; }
        public string ShortName { get; init; } = "";
        public string FullName { get; init; } = "";
        public int Visible { get; init; }
        public double? Progress { get; init; }
        public bool? Completed { get; init; }
        public DateTimeOffset? StartDate { get; init; }
        public DateTimeOffset? EndDate { get; init; }
        public DateTimeOffset? LastAccess { get; init; }
    }
}
