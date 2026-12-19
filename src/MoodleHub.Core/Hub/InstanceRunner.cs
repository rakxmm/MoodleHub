using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;

namespace MoodleHub.Core.Hub
{
    /// <summary>
    /// Runs the same query on all instances in parallel. A failing instance never fails the whole query,
    /// it only adds an error to the result.
    /// </summary>
    public class InstanceRunner
    {
        private readonly MoodleClientFactory _clientFactory;
        private readonly ILogger<InstanceRunner> _logger;
        private readonly int _maxParallelInstances;

        public InstanceRunner(MoodleClientFactory clientFactory, IOptions<MoodleOptions> options, ILogger<InstanceRunner> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
            _maxParallelInstances = options.Value.MaxParallelInstances;
        }

        /// <summary>For queries that return the items of one instance.</summary>
        public async Task<HubResult<T>> QueryAsync<T>(Func<MoodleClient, Task<IEnumerable<T>>> query, CancellationToken ct)
            => await QueryPartsAsync(async client => new HubResult<T>((await query(client)).ToList(), []), ct);

        /// <summary>For queries that may fail only partly within one instance.</summary>
        public async Task<HubResult<T>> QueryPartsAsync<T>(Func<MoodleClient, Task<HubResult<T>>> query, CancellationToken ct)
        {
            var results = await RunAsync(query, (_, error) => new HubResult<T>([], [error]), ct);
            return HubResult<T>.Combine(results);
        }

        /// <summary>One result per instance, in configuration order.</summary>
        /// <param name="onError">Creates the result of an instance that failed.</param>
        public async Task<IReadOnlyList<T>> RunAsync<T>(
            Func<MoodleClient, Task<T>> action, Func<MoodleClient, HubError, T> onError, CancellationToken ct)
        {
            using var slots = new SemaphoreSlim(_maxParallelInstances);

            return await Task.WhenAll(_clientFactory.All.Select(async client =>
            {
                await slots.WaitAsync(ct);
                try
                {
                    return await action(client);
                }
                catch (Exception e) when (!ct.IsCancellationRequested)
                {
                    return onError(client, ToError(client, e));
                }
                finally
                {
                    slots.Release();
                }
            }));
        }

        public HubError ToError(MoodleClient client, Exception e)
        {
            if (e is MoodleException moodle)
                return new HubError(client.Name, moodle.ErrorCode, moodle.Message, moodle is MoodleInvalidTokenException);

            _logger.LogError(e, "Unexpected error while querying {Instance}", client.Name);
            return new HubError(client.Name, MoodleErrorCodes.Unexpected, "Unexpected error, see the log.", false);
        }
    }
}
