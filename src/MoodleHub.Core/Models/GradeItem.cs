namespace MoodleHub.Core.Models
{
    public record GradeItem
    {
        public long Id { get; init; }
        /// <summary>Null for the course total and for category totals.</summary>
        public string? ItemName { get; init; }
        public string? ItemType { get; init; }
        public string? ItemModule { get; init; }
        public long? CmId { get; init; }
        public double? GradeRaw { get; init; }
        public string? GradeFormatted { get; init; }
        public double? GradeMin { get; init; }
        public double? GradeMax { get; init; }
        public string? PercentageFormatted { get; init; }
        public string? WeightFormatted { get; init; }
        public string? Feedback { get; init; }
        public DateTimeOffset? GradeDateGraded { get; init; }
    }
}
