using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MoodleHub.Core;
using MoodleHub.Core.Configuration;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;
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

            try
            {
                _host = CreateHost(e.Args);
                var theme = _host.Services.GetRequiredService<ThemeService>();
                theme.Apply();

                var shell = _host.Services.GetRequiredService<ShellViewModel>();
                MainWindow = new MainWindow(shell, theme);
                MainWindow.Show();
                await shell.StartAsync();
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
            builder.Services.AddMoodleHubDesktop(
                Path.Combine(DataDirectory.Resolve(dataDirectory), "desktop.json"),
                DownloadDirectory.Resolve(downloadDirectory));
            return builder.Build();
        }
    }
}
