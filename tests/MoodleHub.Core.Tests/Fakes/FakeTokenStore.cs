using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;

namespace MoodleHub.Core.Tests
{
    internal class FakeTokenStore : ITokenStore
    {
        private readonly Dictionary<string, string> _tokens = [];

        public FakeTokenStore(params string[] loggedInInstances)
        {
            foreach (var name in loggedInInstances)
                _tokens[name] = $"token-{name}";
        }

        public Task<string?> GetAsync(MoodleInstance instance, CancellationToken ct = default)
            => Task.FromResult(_tokens.GetValueOrDefault(instance.Name));

        public Task SetAsync(MoodleInstance instance, string token, CancellationToken ct = default)
        {
            _tokens[instance.Name] = token;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(MoodleInstance instance, CancellationToken ct = default)
        {
            _tokens.Remove(instance.Name);
            return Task.CompletedTask;
        }
    }
}
