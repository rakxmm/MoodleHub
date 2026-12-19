using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MoodleHub.Core;
using MoodleHub.Core.Configuration;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.Updates;
using MoodleHub.Desktop.ViewModels;
using MoodleHub.Storage;

namespace MoodleHub.Desktop
{
    public partial class App : Application
    {
        private IHost? _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DispatcherUnhandledException += (_, args) =>
            {
                ShowError(args.Exception.Message);
                args.Handled = true;

                // Without a window nobody could close the app
                if (MainWindow == null)
                    Shutdown(1);
            };

            if (UpdateInstaller.IsInstalling(e.Args))
            {
                await UpdateInstaller.InstallAsync(e.Args);
                Shutdown();
                return;
            }

            try
            {
                _host = CreateHost(e.Args);
                var updates = _host.Services.GetRequiredService<UpdateService>();
                if (TryInstallUpdate(updates, e.Args))
                {
                    Shutdown();
                    return;
                }

                var theme = _host.Services.GetRequiredService<ThemeService>();
                theme.Apply();

                var shell = _host.Services.GetRequiredService<ShellViewModel>();
                MainWindow = new MainWindow(shell, theme);
                MainWindow.Show();
                await shell.StartAsync();
                await Task.Run(updates.DownloadNewVersionAsync);
            }
            catch (Exception error) when (error is OptionsValidationException or InvalidDataException)
            {
                ShowError($"{Strings.Current.InvalidSettings}\n\n{error.Message}");
                Shutdown(1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }

        private static bool TryInstallUpdate(UpdateService updates, string[] args)
            => updates.IsReadyToInstall()
                && !UpdateInstaller.IsFinished(args)
                && !InstalledApp.IsRunningTwice()
                && UpdateInstaller.TryStart(updates.ProgramPath, InstalledApp.Current, args);

        private static void ShowError(string message)
            => MessageBox.Show(message, "MoodleHub", MessageBoxButton.OK, MessageBoxImage.Error);

        private static IHost CreateHost(string[] args)
        {
            // The settings lie next to the program, wherever it is started from
            var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
            {
                Args = args,
                ContentRootPath = AppContext.BaseDirectory,
            });
            var dataDirectory = builder.Configuration["DataDirectory"];
            var downloadDirectory = builder.Configuration["DownloadDirectory"];

            builder.Services.AddOptions<MoodleOptions>().BindConfiguration(MoodleOptions.SectionName);
            builder.Services.AddMoodleHubCore();
            builder.Services.AddMoodleHubStorage(dataDirectory);
            builder.Services.AddMoodleHubDesktop(DataDirectory.Resolve(dataDirectory), DownloadDirectory.Resolve(downloadDirectory));
            return builder.Build();
        }
    }
}
