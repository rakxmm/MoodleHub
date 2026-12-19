using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;

namespace MoodleHub.Storage
{
    public static class DependencyInjection
    {
        /// <summary>
        /// Registers the encrypted token file and the list of added instances. All MoodleHub applications use
        /// the same directory and application name, so logging in to one of them is enough.
        /// </summary>
        /// <param name="dataDirectory">Null or empty for the default under the user's local app data.</param>
        public static IServiceCollection AddMoodleHubStorage(this IServiceCollection services, string? dataDirectory = null)
        {
            var directory = DataDirectory.Resolve(dataDirectory);

            var dataProtection = services.AddDataProtection()
                .SetApplicationName("MoodleHub")
                .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(directory, "keys")));
            if (OperatingSystem.IsWindows())
                dataProtection.ProtectKeysWithDpapi();

            services.AddSingleton<ITokenStore>(provider =>
                ActivatorUtilities.CreateInstance<FileTokenStore>(provider, Path.Combine(directory, "tokens.json")));
            services.AddSingleton<IInstanceStore>(provider =>
                ActivatorUtilities.CreateInstance<FileInstanceStore>(provider, Path.Combine(directory, "instances.json")));
            return services;
        }
    }
}
