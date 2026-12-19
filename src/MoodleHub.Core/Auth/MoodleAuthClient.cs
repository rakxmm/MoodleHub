using System.Net.Http.Json;
using System.Text.Json;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Auth
{
    /// <summary>The calls that work without a token: logging in and reading the public site config.</summary>
    public class MoodleAuthClient
    {
        private const string MobileService = "moodle_mobile_app";

        private readonly MoodleHttp _http;

        public MoodleAuthClient(IHttpClientFactory httpClientFactory)
        {
            _http = new MoodleHttp(httpClientFactory);
        }

        /// <summary>Exchanges credentials for a token. The private token is ignored on purpose, nothing here needs it.</summary>
        public async Task<string> GetTokenAsync(
            MoodleInstance instance, string username, string password, CancellationToken ct = default)
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["username"] = username,
                ["password"] = password,
                ["service"] = MobileService,
            });
            using var json = await PostAsync(instance, "login/token.php", content, ct);

            var error = json.RootElement.GetText("error");
            if (error != null)
                throw new MoodleLoginFailedException(
                    instance.Name, json.RootElement.GetText("errorcode") ?? MoodleErrorCodes.Unexpected, error);

            return json.RootElement.GetText("token") ?? throw MoodleHttp.InvalidResponse(instance.Name);
        }

        public async Task<PublicConfig> GetPublicConfigAsync(MoodleInstance instance, CancellationToken ct = default)
        {
            var content = JsonContent.Create(new[]
            {
                new { index = 0, methodname = "tool_mobile_get_public_config", args = new { } },
            });
            using var json = await PostAsync(instance, "lib/ajax/service-nologin.php", content, ct);

            // Normally a list with one result per call, a failure before that is a plain error object
            var isList = json.RootElement.ValueKind == JsonValueKind.Array && json.RootElement.GetArrayLength() > 0;
            var result = isList ? json.RootElement[0] : json.RootElement;

            var data = result.GetProperty("data", JsonValueKind.Object);
            if (data != null)
                return MoodleHttp.Deserialize<PublicConfig>(instance.Name, data.Value);

            var error = result.GetProperty("exception", JsonValueKind.Object) ?? result;
            throw new MoodleException(
                instance.Name,
                error.GetText("errorcode") ?? MoodleErrorCodes.InvalidResponse,
                error.GetText("message") ?? error.GetText("error") ?? "Moodle did not return its public config.");
        }

        private async Task<JsonDocument> PostAsync(MoodleInstance instance, string path, HttpContent content, CancellationToken ct)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(instance.BaseUri, path)) { Content = content };
            return await _http.GetJsonAsync(instance.Name, request, ct);
        }
    }
}
