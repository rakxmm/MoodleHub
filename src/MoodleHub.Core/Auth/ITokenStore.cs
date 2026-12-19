using MoodleHub.Core.Configuration;

namespace MoodleHub.Core.Auth
{
    /// <summary>
    /// Stores web service tokens, never passwords. Implementations must not return a token
    /// that was saved for a different base URL: it would be sent to the wrong server.
    /// </summary>
    public interface ITokenStore
    {
        Task<string?> GetAsync(MoodleInstance instance, CancellationToken ct = default);

        Task SetAsync(MoodleInstance instance, string token, CancellationToken ct = default);

        Task RemoveAsync(MoodleInstance instance, CancellationToken ct = default);
    }
}
