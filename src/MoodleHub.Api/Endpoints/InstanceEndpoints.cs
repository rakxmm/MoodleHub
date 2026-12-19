using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;

namespace MoodleHub.Api.Endpoints
{
    /// <summary>Endpoints for one instance. Errors of that instance become the status code.</summary>
    public static class InstanceEndpoints
    {
        public static void MapInstanceEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/instances", (AccountService accounts, CancellationToken ct) => accounts.GetInstancesAsync(ct))
                .WithTags("Instances")
                .WithSummary("Configured instances with login status and site info");

            var instance = app.MapGroup("/instances/{name}")
                .WithTags("Instance")
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status502BadGateway);

            instance.MapGet("/public-config", (string name, AccountService accounts, CancellationToken ct) =>
                    accounts.GetPublicConfigAsync(name, ct))
                .WithSummary("Login type detection, works without login");

            instance.MapPost("/login", async (string name, LoginRequest login, AccountService accounts, CancellationToken ct) =>
                    string.IsNullOrWhiteSpace(login.Username) || string.IsNullOrEmpty(login.Password)
                        ? Results.Problem("Username and password are required.", statusCode: StatusCodes.Status400BadRequest)
                        : Results.Ok(await accounts.LoginAsync(name, login.Username, login.Password, ct)))
                .Produces<SiteInfo>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .WithSummary("Get and store a token; the password is not stored");

            instance.MapDelete("/login", async (string name, AccountService accounts, CancellationToken ct) =>
                {
                    await accounts.LogoutAsync(name, ct);
                    return TypedResults.NoContent();
                })
                .WithSummary("Forget the stored token");

            var course = instance.MapGroup("/courses/{id:long}")
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden);

            course.MapGet("/contents", (string name, long id, MoodleHubService hub, CancellationToken ct) =>
                    hub.GetCourseContentsAsync(name, id, ct: ct))
                .WithSummary("Sections, modules and files of a course");

            course.MapGet("/grades", (string name, long id, MoodleHubService hub, CancellationToken ct) =>
                    hub.GetCourseGradesAsync(name, id, ct))
                .WithSummary("Grade items of a course");

            course.MapGet("/assignments", (string name, long id, MoodleHubService hub, CancellationToken ct) =>
                    hub.GetAssignmentsAsync(name, id, ct))
                .WithSummary("Assignments of a course with submission status");

            instance.MapGet("/file", async (string name, string url, MoodleHubService hub, HttpContext http, CancellationToken ct) =>
                {
                    var file = await hub.DownloadAsync(name, url, ct);
                    http.Response.RegisterForDispose(file);
                    http.Response.ContentLength = file.Length;

                    // Always an attachment: an HTML file from a course must not run with this API's origin
                    http.Response.Headers.XContentTypeOptions = "nosniff";
                    return Results.Stream(file.Content, file.ContentType, file.FileName);
                })
                .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .WithSummary("Download a file by the fileurl Moodle returned");
        }
    }
}
