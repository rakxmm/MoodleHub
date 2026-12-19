using System.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Http;
using MoodleHub.Core.Hub;

namespace MoodleHub.Core
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers everything except <see cref="ITokenStore"/>, <see cref="IInstanceStore"/> and the binding
        /// of <see cref="MoodleOptions"/>, which depend on the host application.
        /// </summary>
        public static IServiceCollection AddMoodleHubCore(this IServiceCollection services)
        {
            services.AddLogging();
            services.AddMemoryCache();
            services.AddMoodleHttpClient();

            services.AddSingleton<IValidateOptions<MoodleOptions>, MoodleOptionsValidator>();
            services.AddSingleton<MoodleAuthClient>();
            services.AddSingleton<MoodleClientFactory>();
            services.AddSingleton<CourseContentCache>();
            services.AddSingleton<InstanceRunner>();
            services.AddSingleton<AccountService>();
            services.AddSingleton<MoodleHubService>();
            return services;
        }

        private static void AddMoodleHttpClient(this IServiceCollection services)
        {
            services.AddHttpClient(MoodleHttp.ClientName)
                .ConfigureHttpClient((provider, client) =>
                {
                    var options = provider.GetRequiredService<IOptions<MoodleOptions>>().Value;
                    client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
                    client.DefaultRequestHeaders.UserAgent.ParseAdd("MoodleHub/1.0");
                })
                .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
                {
                    AllowAutoRedirect = false,
                    UseCookies = false,
                    AutomaticDecompression = DecompressionMethods.All,
                })
                // Download URLs contain the token, so request URLs must never reach the log
                .RemoveAllLoggers();
        }
    }
}
