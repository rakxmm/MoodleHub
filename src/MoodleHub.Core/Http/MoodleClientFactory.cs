using Microsoft.Extensions.Options;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;

namespace MoodleHub.Core.Http
{
    /// <summary>Holds one <see cref="MoodleClient"/> per instance, from the configuration and added by the user.</summary>
    public class MoodleClientFactory
    {
        private readonly MoodleOptions _options;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ITokenStore _tokenStore;
        private readonly IInstanceStore _instanceStore;
        private readonly Lock _lock = new();

        // Replaced as a whole, so a running query keeps the list it started with
        private volatile IReadOnlyList<MoodleClient> _clients;

        public MoodleClientFactory(
            IOptions<MoodleOptions> options,
            IHttpClientFactory httpClientFactory,
            ITokenStore tokenStore,
            IInstanceStore instanceStore)
        {
            _options = options.Value;
            _httpClientFactory = httpClientFactory;
            _tokenStore = tokenStore;
            _instanceStore = instanceStore;
            _clients = _options.Instances.Select(CreateClient).ToList();

            foreach (var instance in instanceStore.Load())
            {
                // The configuration wins when the same Moodle was put there later
                if (Find(instance.Name) == null && !Contains(instance.BaseUrl))
                    _clients = [.. _clients, CreateClient(instance)];
            }
        }

        /// <summary>All clients, the configured ones first.</summary>
        public IReadOnlyList<MoodleClient> All => _clients;

        public MoodleClient Get(string name)
            => Find(name) ?? throw new UnknownMoodleInstanceException(name);

        public bool Contains(string baseUrl)
        {
            var baseUri = new MoodleInstance { BaseUrl = baseUrl }.BaseUri;
            return _clients.Any(x => x.Instance.BaseUri == baseUri);
        }

        /// <summary>Only instances added by the user can be removed, the others are in the configuration file.</summary>
        public bool IsAdded(MoodleClient client)
            => !_options.Instances.Contains(client.Instance);

        public MoodleInstance Add(string baseUrl)
        {
            lock (_lock)
            {
                if (Contains(baseUrl))
                    throw new InstanceRejectedException(InstanceRejection.AlreadyAdded);

                var instance = new MoodleInstance
                {
                    Name = MoodleAddress.SuggestName(baseUrl, _clients.Select(x => x.Name)),
                    BaseUrl = baseUrl,
                };
                Save([.. _clients, CreateClient(instance)]);
                return instance;
            }
        }

        public void Remove(MoodleClient client)
        {
            if (!IsAdded(client))
                throw new InstanceRejectedException(InstanceRejection.Configured);

            lock (_lock)
            {
                Save(_clients.Where(x => x != client).ToList());
            }
        }

        private void Save(IReadOnlyList<MoodleClient> clients)
        {
            _instanceStore.Save(clients.Where(IsAdded).Select(x => x.Instance).ToList());
            _clients = clients;
        }

        private MoodleClient? Find(string name)
            => _clients.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        private MoodleClient CreateClient(MoodleInstance instance)
            => new MoodleClient(instance, _httpClientFactory, _tokenStore, _options.MaxParallelRequestsPerInstance);
    }
}
