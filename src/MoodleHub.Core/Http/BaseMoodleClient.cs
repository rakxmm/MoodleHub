using System.Text.Json;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;

namespace MoodleHub.Core.Http
{
    /// <summary>
    /// Talks to one Moodle instance: adds the token, limits parallel requests and turns errors into exceptions.
    /// It knows nothing about the single web service functions, those are in <see cref="MoodleClient"/>.
    /// </summary>
    public abstract class BaseMoodleClient
    {
        private static readonly string[] InvalidTokenCodes = ["invalidtoken", "invalidtimedtoken"];

        private static readonly string[] AccessDeniedCodes =
            ["nopermissions", "nopermissiontoviewgrades", "requireloginerror", "errorcoursecontextnotvalid"];

        private readonly MoodleHttp _http;
        private readonly ITokenStore _tokenStore;
        private readonly SemaphoreSlim _slots;

        protected BaseMoodleClient(
            MoodleInstance instance, IHttpClientFactory httpClientFactory, ITokenStore tokenStore, int maxParallelRequests)
        {
            Instance = instance;
            _http = new MoodleHttp(httpClientFactory);
            _tokenStore = tokenStore;
            _slots = new SemaphoreSlim(maxParallelRequests);
        }

        public MoodleInstance Instance { get; }

        public string Name => Instance.Name;

        /// <summary>Calls any web service function.</summary>
        public async Task<T> CallAsync<T>(string function, Dictionary<string, object?> args, CancellationToken ct = default)
        {
            var fields = new Dictionary<string, object?>(args)
            {
                ["wstoken"] = await GetTokenAsync(ct),
                ["wsfunction"] = function,
            };
            var url = new Uri(Instance.BaseUri, "webservice/rest/server.php?moodlewsrestformat=json");
            using var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new FormUrlEncodedContent(MoodleParamEncoder.Encode(fields)),
            };

            await _slots.WaitAsync(ct);
            try
            {
                using var json = await _http.GetJsonAsync(Name, request, ct);

                // Moodle reports errors with HTTP 200 and an object that has an "exception" field
                if (json.RootElement.GetText("exception") != null)
                    throw ToException(json.RootElement);

                return MoodleHttp.Deserialize<T>(Name, json.RootElement);
            }
            finally
            {
                _slots.Release();
            }
        }

        /// <summary>Opens a file from a fileurl that Moodle returned. URLs outside this instance are refused.</summary>
        public async Task<MoodleFile> DownloadAsync(string fileUrl, CancellationToken ct = default)
        {
            var url = MoodleFileUrl.WithToken(Instance, fileUrl, await GetTokenAsync(ct));
            using var request = new HttpRequestMessage(HttpMethod.Get, url);

            // The response stays open, the caller still reads the file from it
            var response = await _http.SendAsync(Name, request, HttpCompletionOption.ResponseHeadersRead, ct);
            try
            {
                var content = await response.Content.ReadAsStreamAsync(ct);
                var disposition = response.Content.Headers.ContentDisposition;

                // Real files always have a Content-Disposition, bare JSON is an error report
                if (disposition == null && response.Content.Headers.ContentType?.MediaType == "application/json")
                {
                    using var error = await MoodleHttp.ParseAsync(Name, content, ct);
                    throw ToException(error.RootElement);
                }

                var fileName = disposition?.FileNameStar ?? disposition?.FileName?.Trim('"') ?? GetLastSegment(fileUrl);
                return new MoodleFile(response, content, fileName);
            }
            catch
            {
                response.Dispose();
                throw;
            }
        }

        protected async Task<string> GetTokenAsync(CancellationToken ct)
            => await _tokenStore.GetAsync(Instance, ct)
                ?? throw new MoodleInvalidTokenException(Name, MoodleErrorCodes.NotLoggedIn, $"Not logged in to '{Name}'.");

        private MoodleException ToException(JsonElement json)
        {
            var code = json.GetText("errorcode") ?? MoodleErrorCodes.Unexpected;
            var message = json.GetText("message") ?? json.GetText("error") ?? "Moodle reported an error without a message.";

            if (InvalidTokenCodes.Contains(code))
                return new MoodleInvalidTokenException(Name, code, $"The token for '{Name}' is invalid or expired. Log in again.");

            if (AccessDeniedCodes.Contains(code))
                return new MoodleAccessDeniedException(Name, code, message);

            return new MoodleException(Name, code, message);
        }

        private static string GetLastSegment(string url)
            => Uri.UnescapeDataString(new Uri(url).Segments.Last()).Trim('/');
    }
}
