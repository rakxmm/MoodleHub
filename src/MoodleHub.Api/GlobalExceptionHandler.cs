using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MoodleHub.Core.Errors;

namespace MoodleHub.Api
{
    /// <summary>Central place that turns thrown exceptions into ProblemDetails HTTP responses.</summary>
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;

        public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
        {
            _problemDetailsService = problemDetailsService;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            var problemDetails = exception switch
            {
                MoodleInvalidTokenException => Create(StatusCodes.Status401Unauthorized, "Login required", exception),
                MoodleLoginFailedException => Create(StatusCodes.Status401Unauthorized, "Login failed", exception),
                MoodleAccessDeniedException => Create(StatusCodes.Status403Forbidden, "Access denied by Moodle", exception),
                MoodleException => Create(StatusCodes.Status502BadGateway, "Moodle error", exception),
                UnknownMoodleInstanceException => Create(StatusCodes.Status404NotFound, "Unknown instance", exception),
                SubmissionRejectedException => Create(StatusCodes.Status400BadRequest, "Submission refused", exception),
                MoodleFileUrlException => Create(StatusCodes.Status400BadRequest, "URL refused", exception),
                BadHttpRequestException badRequest => Create(badRequest.StatusCode, "Bad request", exception),
                _ => null,
            };

            // The default handler logs everything else and answers with 500
            if (problemDetails == null)
                return false;

            httpContext.Response.StatusCode = problemDetails.Status!.Value;
            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                ProblemDetails = problemDetails,
            });
        }

        private static ProblemDetails Create(int status, string title, Exception exception)
        {
            var problemDetails = new ProblemDetails { Status = status, Title = title, Detail = exception.Message };
            if (exception is MoodleException moodleException)
            {
                problemDetails.Extensions["moodleInstance"] = moodleException.Instance;
                problemDetails.Extensions["errorCode"] = moodleException.ErrorCode;
            }
            return problemDetails;
        }
    }
}
