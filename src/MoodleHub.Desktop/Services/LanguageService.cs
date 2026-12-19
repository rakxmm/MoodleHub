using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Switches the texts of the app and remembers the choice.</summary>
    public class LanguageService
    {
        private readonly SettingsStore _settingsStore;

        public LanguageService(SettingsStore settingsStore)
        {
            _settingsStore = settingsStore;
            Translator.Instance.Strings = Create(Language);
        }

        public event Action? Changed;

        public AppLanguage Language => _settingsStore.Settings.Language;

        public void Set(AppLanguage language)
        {
            _settingsStore.Update(x => x.Language = language);
            Translator.Instance.Strings = Create(language);
            Changed?.Invoke();
        }

        private static Strings Create(AppLanguage language)
            => language switch
            {
                AppLanguage.English => new EnglishStrings(),
                _ => new SlovakStrings(),
            };
    }
}
