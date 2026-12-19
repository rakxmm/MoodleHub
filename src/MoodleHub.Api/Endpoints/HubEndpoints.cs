using MoodleHub.Core.Hub;

namespace MoodleHub.Api.Endpoints
{
    /// <summary>Endpoints over all instances. They answer 200 and list failed instances in "errors".</summary>
    public static class HubEndpoints
    {
        private const int MaxDeadlineDays = 365;

        public static void MapHubEndpoints(this IEndpointRouteBuilder app)
        {
            var hubGroup = app.MapGroup("").WithTags("All instances");

            hubGroup.MapGet("/courses", (MoodleHubService hub, CancellationToken ct) => hub.GetCoursesAsync(ct))
                .WithSummary("Courses of all instances");

            hubGroup.MapGet("/deadlines", async (MoodleHubService hub, TimeProvider time, CancellationToken ct, int days = 14) =>
                {
                    if (days is < 1 or > MaxDeadlineDays)
                        return Results.Problem($"days must be between 1 and {MaxDeadlineDays}.", statusCode: StatusCodes.Status400BadRequest);

                    var now = time.GetUtcNow();
                    return Results.Ok(await hub.GetDeadlinesAsync(now, now.AddDays(days), ct));
                })
                .Produces<HubResult<HubDeadline>>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Upcoming deadlines of all instances, sorted by time");

            hubGroup.MapGet("/grades", (MoodleHubService hub, CancellationToken ct) => hub.GetGradesAsync(ct))
                .WithSummary("Course grades of all instances");

            hubGroup.MapGet("/materials/search", async (string q, MoodleHubService hub, CancellationToken ct) =>
                    string.IsNullOrWhiteSpace(q)
                        ? Results.Problem("q must not be empty.", statusCode: StatusCodes.Status400BadRequest)
                        : Results.Ok(await hub.SearchMaterialsAsync(q.Trim(), ct)))
                .Produces<HubResult<MaterialMatch>>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Find modules and files by name");
        }
    }
}
