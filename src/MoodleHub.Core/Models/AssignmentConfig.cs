namespace MoodleHub.Core.Models
{
    /// <summary>One setting of a submission type, e.g. how many files can be submitted.</summary>
    public record AssignmentConfig
    {
        public string Plugin { get; init; } = "";
        public string SubType { get; init; } = "";
        public string Name { get; init; } = "";
        public string? Value { get; init; }
    }
}
