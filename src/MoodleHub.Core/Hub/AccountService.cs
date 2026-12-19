using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Http;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <summary>The instances themselves: adding and removing them, logging in and out.</summary>
    public class AccountService
    {
        private readonly MoodleClientFactory _clientFactory;
        private readonly MoodleAuthClient _authClient;
        private readonly ITokenStore _tokenStore;
        private readonly InstanceRunner _runner;

        public AccountService(
            MoodleClientFactory clientFactory,
            MoodleAuthClient authClient,
            ITokenStore tokenStore,
            InstanceRunner runner)
        {
            _clientFactory = clientFactory;
            _authClient = authClient;
            _tokenStore = tokenStore;
            _runner = runner;
        }

        public async Task<IReadOnlyList<InstanceStatus>> GetInstancesAsync(CancellationToken ct = default)
            => await _runner.RunAsync(
                async client => CreateStatus(client, LoginState.LoggedIn) with
                {
                    Site = await client.GetSiteInfoAsync(refresh: true, ct),
                },
                (client, error) => CreateStatus(client, GetLoginState(error)) with { Error = error.Message },
                ct);

        public async Task<PublicConfig> GetPublicConfigAsync(string instance, CancellationToken ct = default)
            => await _authClient.GetPublicConfigAsync(_clientFactory.Get(instance).Instance, ct);

        /// <summary>Gets and stores a token. The password is used only for this and never stored.</summary>
        public async Task<SiteInfo> LoginAsync(string instance, string username, string password, CancellationToken ct = default)
        {
            var client = _clientFactory.Get(instance);
            var token = await _authClient.GetTokenAsync(client.Instance, username, password, ct);
            await _tokenStore.SetAsync(client.Instance, token, ct);
            return await client.GetSiteInfoAsync(refresh: true, ct);
        }

        public async Task LogoutAsync(string instance, CancellationToken ct = default)
            => await _tokenStore.RemoveAsync(_clientFactory.Get(instance).Instance, ct);

        /// <summary>Checks the address, adds the instance and remembers it. Nothing is added when this throws.</summary>
        public async Task<MoodleInstance> AddInstanceAsync(string address, CancellationToken ct = default)
        {
            var baseUrl = MoodleAddress.ToBaseUrl(address)
                ?? throw new InstanceRejectedException(InstanceRejection.InvalidAddress);

            if (_clientFactory.Contains(baseUrl))
                throw new InstanceRejectedException(InstanceRejection.AlreadyAdded);

            var config = await FindMoodleAsync(baseUrl, ct);
            CheckPasswordLogin(config);
            return _clientFactory.Add(GetActualBaseUrl(baseUrl, config));
        }

        /// <summary>Forgets an added instance together with its token.</summary>
        public async Task RemoveInstanceAsync(string instance, CancellationToken ct = default)
        {
            var client = _clientFactory.Get(instance);
            _clientFactory.Remove(client);
            await _tokenStore.RemoveAsync(client.Instance, ct);
        }

        /// <summary>Throws when MoodleHub cannot log in there with a username and password.</summary>
        public static void CheckPasswordLogin(PublicConfig config)
        {
            if (config.LoginType != MoodleLoginType.InApp)
                throw new InstanceRejectedException(InstanceRejection.BrowserLogin);

            if (!config.PasswordLoginSupported)
                throw new InstanceRejectedException(InstanceRejection.ServicesDisabled);
        }

        private async Task<PublicConfig> FindMoodleAsync(string baseUrl, CancellationToken ct)
        {
            try
            {
                var instance = new MoodleInstance { Name = new Uri(baseUrl).Host, BaseUrl = baseUrl };
                return await _authClient.GetPublicConfigAsync(instance, ct);
            }
            catch (MoodleException e) when (e.ErrorCode is MoodleErrorCodes.HttpError or MoodleErrorCodes.InvalidResponse)
            {
                throw new InstanceRejectedException(InstanceRejection.NotMoodle);
            }
        }

        // Moodle knows its exact address. Another host is never accepted silently, the password would go there
        private static string GetActualBaseUrl(string baseUrl, PublicConfig config)
        {
            if (string.IsNullOrEmpty(config.WwwRoot))
                return baseUrl;

            var actual = MoodleAddress.ToBaseUrl(config.WwwRoot);
            if (actual == null || new Uri(actual).Authority != new Uri(baseUrl).Authority)
                throw new InstanceRejectedException(InstanceRejection.DifferentAddress, config.WwwRoot);

            return actual;
        }

        private InstanceStatus CreateStatus(MoodleClient client, LoginState login)
            => new InstanceStatus(client.Name, client.Instance.BaseUrl, _clientFactory.IsAdded(client), login);

        private static LoginState GetLoginState(HubError error)
        {
            if (error.Code == MoodleErrorCodes.NotLoggedIn)
                return LoginState.LoggedOut;

            return error.LoginRequired ? LoginState.TokenInvalid : LoginState.Unavailable;
        }
    }
}
