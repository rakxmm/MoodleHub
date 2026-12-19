using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Cryptography;

namespace MoodleHub.Desktop.Updates
{
    /// <summary>Reads the releases of MoodleHub on GitHub.</summary>
    public class ReleaseClient
    {
        public const string HttpClientName = "github";

        private const string LatestReleaseUrl = "https://api.github.com/repos/rakxmm/MoodleHub/releases/latest";

        private readonly IHttpClientFactory _httpClientFactory;

        public ReleaseClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<Release?> GetLatestAsync()
        {
            using var client = _httpClientFactory.CreateClient(HttpClientName);
            return await client.GetFromJsonAsync<Release>(LatestReleaseUrl);
        }

        /// <summary>Downloads the file and throws when it is not exactly the one that was released.</summary>
        public async Task DownloadAsync(ReleaseAsset asset, string path)
        {
            using (var client = _httpClientFactory.CreateClient(HttpClientName))
            using (var content = await client.GetStreamAsync(asset.Url))
            using (var file = File.Create(path))
                await content.CopyToAsync(file);

            if (await GetDigestAsync(path) != asset.Digest)
                throw new InvalidDataException($"The downloaded file {asset.Name} differs from the released one.");
        }

        private static async Task<string> GetDigestAsync(string path)
        {
            using var file = File.OpenRead(path);
            var hash = await SHA256.HashDataAsync(file);
            return "sha256:" + Convert.ToHexStringLower(hash);
        }
    }
}
