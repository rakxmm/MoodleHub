using System.IO;
using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.Updates;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddMoodleHubDesktop(this IServiceCollection services, string dataDirectory, string downloadDirectory)
        {
            services.AddSingleton(x => ActivatorUtilities.CreateInstance<SettingsStore>(x, Path.Combine(dataDirectory, "desktop.json")));
            services.AddSingleton(x => ActivatorUtilities.CreateInstance<FileOpener>(x, downloadDirectory));
            services.AddSingleton<ThemeService>();
            services.AddSingleton<LanguageService>();

            // GitHub refuses requests that do not say which program sent them
            services.AddHttpClient(ReleaseClient.HttpClientName)
                .ConfigureHttpClient(x => x.DefaultRequestHeaders.UserAgent.ParseAdd("MoodleHub"));
            services.AddSingleton(InstalledApp.Current);
            services.AddSingleton<ReleaseClient>();
            services.AddSingleton(x => ActivatorUtilities.CreateInstance<UpdateService>(x, Path.Combine(dataDirectory, "update")));

            services.AddSingleton<ContentItemFactory>();
            services.AddSingleton<CourseCatalog>();
            services.AddSingleton<SettingsViewModelFactory>();
            services.AddSingleton<ShellViewModel>();
            return services;
        }
    }
}
