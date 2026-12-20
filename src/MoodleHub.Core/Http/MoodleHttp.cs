using System.Text.Json;
using MoodleHub.Core.Errors;

namespace MoodleHub.Core.Http
{
    /// <summary>Sends requests and turns every transport problem into a <see cref="MoodleException"/>.</summary>
    public class MoodleHttp
    {
        public const string ClientName = "moodle";

        private readonly IHttpClientFactory _httpClientFactory;

        public MoodleHttp(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        /// <param name="timeout">Null for the timeout from the settings.</param>
        public async Task<JsonDocument> GetJsonAsync(
            string instance, HttpRequestMessage request, CancellationToken ct, TimeSpan? timeout = null)
        {
            using var response = await SendAsync(instance, request, HttpCompletionOption.ResponseContentRead, ct, timeout);
            await using var body = await response.Content.ReadAsStreamAsync(ct);
            return await ParseAsync(instance, body, ct);
        }

        public async Task<HttpResponseMessage> SendAsync(
            string instance, HttpRequestMessage request, HttpCompletionOption completion, CancellationToken ct, TimeSpan? timeout = null)
        {
            var client = _httpClientFactory.CreateClient(ClientName);
            client.Timeout = timeout ?? client.Timeout;

            HttpResponseMessage response;
            try
            {
                response = await client.SendAsync(request, completion, ct);
            }
            catch (HttpRequestException e) when (e.HttpRequestError == HttpRequestError.SecureConnectionError)
            {
                throw new MoodleException(instance, MoodleErrorCodes.InsecureConnection,
                    $"Moodle '{instance}' has no valid certificate, so a password must not be sent there.", e);
            }
            catch (HttpRequestException e)
            {
                throw new MoodleException(instance, MoodleErrorCodes.Unreachable, $"Moodle '{instance}' is not reachable.", e);
            }
            catch (OperationCanceledException e) when (!ct.IsCancellationRequested)
            {
                throw new MoodleException(instance, MoodleErrorCodes.Timeout, $"Moodle '{instance}' did not answer in time.", e);
            }

            if (response.IsSuccessStatusCode)
                return response;

            var status = (int)response.StatusCode;
            response.Dispose();

            // Redirects are never followed: a 307/308 would resend the token or password to another host
            if (status >= 300 && status < 400)
                throw new MoodleException(instance, MoodleErrorCodes.Redirect,
                    $"Moodle '{instance}' answered with a redirect ({status}). Check its BaseUrl.");

            throw new MoodleException(instance, MoodleErrorCodes.HttpError, $"Moodle '{instance}' answered with HTTP {status}.");
        }

        public static async Task<JsonDocument> ParseAsync(string instance, Stream body, CancellationToken ct)
        {
            try
            {
                return await JsonDocument.ParseAsync(body, cancellationToken: ct);
            }
            catch (JsonException e)
            {
                throw InvalidResponse(instance, e);
            }
        }

        public static T Deserialize<T>(string instance, JsonElement json)
        {
            try
            {
                return json.Deserialize<T>(MoodleJson.Options) ?? throw InvalidResponse(instance);
            }
            catch (JsonException e)
            {
                throw InvalidResponse(instance, e);
            }
        }

        public static MoodleException InvalidResponse(string instance, Exception? inner = null)
            => new MoodleException(instance, MoodleErrorCodes.InvalidResponse,
                $"Moodle '{instance}' sent a response MoodleHub does not understand.", inner);
    }
}
