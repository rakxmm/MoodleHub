using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;

namespace MoodleHub.Core.Configuration
{
    public class MoodleOptionsValidator : IValidateOptions<MoodleOptions>
    {
        public ValidateOptionsResult Validate(string? name, MoodleOptions options)
        {
            var errors = new List<string>();

            foreach (var instance in options.Instances)
            {
                if (!Regex.IsMatch(instance.Name, @"\A[A-Za-z0-9_-]+\z"))
                    errors.Add($"Moodle instance name '{instance.Name}' may only contain letters, digits, '-' and '_'.");

                if (!IsValidBaseUrl(instance.BaseUrl))
                    errors.Add($"Moodle instance '{instance.Name}' needs an absolute https BaseUrl without query or credentials (http is allowed for localhost only).");
            }

            var uniqueNames = options.Instances.Select(x => x.Name).Distinct(StringComparer.OrdinalIgnoreCase);
            if (uniqueNames.Count() != options.Instances.Count)
                errors.Add("Moodle instance names must be unique.");

            if (options.ContentCacheMinutes < 0)
                errors.Add("ContentCacheMinutes must not be negative.");

            if (options.MaxParallelInstances < 1 || options.MaxParallelRequestsPerInstance < 1)
                errors.Add("MaxParallelInstances and MaxParallelRequestsPerInstance must be at least 1.");

            if (options.RequestTimeoutSeconds < 1)
                errors.Add("RequestTimeoutSeconds must be at least 1.");

            return errors.Count > 0 ? ValidateOptionsResult.Fail(errors) : ValidateOptionsResult.Success;
        }

        private static bool IsValidBaseUrl(string baseUrl)
        {
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
                return false;

            // Passwords and tokens are sent to this URL, so plain http is only fine on this computer
            var isSecure = uri.Scheme == Uri.UriSchemeHttps || (uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback);
            return isSecure && uri.UserInfo == "" && uri.Query == "" && uri.Fragment == "";
        }
    }
}
