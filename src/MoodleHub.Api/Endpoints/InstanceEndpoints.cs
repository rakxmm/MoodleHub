using Microsoft.AspNetCore.Mvc;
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

            // PUT is also the protection against other websites: a browser asks first if a page may send it,
            // and this API never agrees. A POST with files would be sent without asking.
            course.MapPut("/assignments/{assignmentId:long}/submission", async (
                    string name, long id, long assignmentId, IFormFileCollection files, [FromForm] bool? acceptStatement,
                    MoodleHubService hub, CancellationToken ct) =>
                {
                    var submitted = files.Select(x => new SubmissionFile(Path.GetFileName(x.FileName), x.Length, x.OpenReadStream)).ToList();
                    await hub.SubmitFilesAsync(name, id, assignmentId, submitted, acceptStatement == true, ct);
                    return TypedResults.NoContent();
                })
                .DisableAntiforgery()
                .WithFormOptions(multipartBodyLengthLimit: long.MaxValue)
                .WithMetadata(new DisableRequestSizeLimitAttribute())
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Submit files to an assignment instead of those submitted before; it may not be possible to take it back");

            instance.MapGet("/forums/{forumId:long}/discussions", (string name, long forumId, MoodleHubService hub, CancellationToken ct) =>
                    hub.GetDiscussionsAsync(name, forumId, ct))
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .WithSummary("Discussions of a forum; forumId is the instance of the forum module in the course contents");

            instance.MapGet("/discussions/{discussionId:long}/posts", (string name, long discussionId, MoodleHubService hub, CancellationToken ct) =>
                    hub.GetPostsAsync(name, discussionId, ct))
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .WithSummary("Posts of a discussion");

            // The JSON body also keeps other websites out, a browser asks first if a page may send it
            instance.MapPost("/posts/{postId:long}/replies", async (
                    string name, long postId, ReplyRequest reply, MoodleHubService hub, CancellationToken ct) =>
                {
                    if (string.IsNullOrWhiteSpace(reply.Subject) || string.IsNullOrWhiteSpace(reply.Message))
                        return Results.Problem("Subject and message are required.", statusCode: StatusCodes.Status400BadRequest);

                    await hub.ReplyAsync(name, postId, reply.Subject, reply.Message, ct);
                    return Results.NoContent();
                })
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .WithSummary("Publish a reply to a post, the message is plain text");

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
