namespace MoodleHub.Core.Models
{
    public record CourseGrade
    {
        public long CourseId { get; init; }
        public string? Grade { get; init; }
        public double? RawGrade { get; init; }
    }
}
