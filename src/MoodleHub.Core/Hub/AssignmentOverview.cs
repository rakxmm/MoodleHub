using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    public record AssignmentOverview(Assignment Assignment, SubmissionStatus? Status, string? StatusError);
}
