using Microsoft.Extensions.DependencyInjection;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddMoodleHubDesktop(this IServiceCollection services, string settingsPath, string downloadDirectory)
        {
            services.AddSingleton(provider => ActivatorUtilities.CreateInstance<SettingsStore>(provider, settingsPath));
            services.AddSingleton(provider => ActivatorUtilities.CreateInstance<FileOpener>(provider, downloadDirectory));
            services.AddSingleton<ThemeService>();
            services.AddSingleton<LanguageService>();
            services.AddSingleton<ContentItemFactory>();
            services.AddSingleton<CourseCatalog>();
            services.AddSingleton<ShellViewModel>();
            return services;
        }
    }
}
