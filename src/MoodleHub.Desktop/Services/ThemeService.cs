using System.IO;
using System.Windows;
using System.Windows.Media;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using MoodleHub.Storage;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Swaps the colour dictionary and remembers the choice.</summary>
    public class ThemeService
    {
        private const string PersonalizeKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

        private readonly JsonFile<AppSettings> _settingsFile;

        public ThemeService(string settingsPath, ILogger<ThemeService> logger)
        {
            _settingsFile = new JsonFile<AppSettings>(settingsPath, logger);
            Theme = _settingsFile.Read().Theme;
            SystemEvents.UserPreferenceChanged += (_, _) => Application.Current?.Dispatcher.BeginInvoke(FollowSystem);
        }

        public event Action? Changed;

        public AppTheme Theme { get; private set; }

        public bool IsDark { get; private set; }

        public void Set(AppTheme theme)
        {
            Theme = theme;
            Apply();

            try
            {
                _settingsFile.Write(new AppSettings { Theme = theme });
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The theme still applies, it just will not be remembered
            }
        }

        public void Apply()
        {
            IsDark = ShouldBeDark();

            // The colours are always the first dictionary in App.xaml
            var name = IsDark ? "Dark" : "Light";
            Application.Current.Resources.MergedDictionaries[0] = new ResourceDictionary
            {
                Source = new Uri($"/MoodleHub;component/Themes/{name}.xaml", UriKind.Relative),
            };

            foreach (Window window in Application.Current.Windows)
                ApplyTitleBar(window);

            Changed?.Invoke();
        }

        public void ApplyTitleBar(Window window)
        {
            var sidebar = (SolidColorBrush)Application.Current.Resources["SidebarBrush"];
            TitleBar.Apply(window, IsDark, sidebar.Color);
        }

        private void FollowSystem()
        {
            if (IsDark != ShouldBeDark())
                Apply();
        }

        private bool ShouldBeDark()
            => Theme == AppTheme.System
                ? Registry.GetValue(PersonalizeKey, "AppsUseLightTheme", 1) is 0
                : Theme == AppTheme.Dark;
    }
}
