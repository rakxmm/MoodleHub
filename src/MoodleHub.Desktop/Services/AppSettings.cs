using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Services
{
    /// <summary>What the app remembers between starts.</summary>
    public class AppSettings
    {
        public AppTheme Theme { get; set; }

        public AppLanguage Language { get; set; }

        public bool AutomaticUpdates { get; set; } = true;
    }
}
