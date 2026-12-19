using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.Updates;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Knows everything the settings need, so the window does not have to.</summary>
    public class SettingsViewModelFactory
    {
        private readonly AccountService _accountService;
        private readonly ThemeService _themeService;
        private readonly LanguageService _languageService;
        private readonly UpdateService _updateService;

        public SettingsViewModelFactory(
            AccountService accountService,
            ThemeService themeService,
            LanguageService languageService,
            UpdateService updateService)
        {
            _accountService = accountService;
            _themeService = themeService;
            _languageService = languageService;
            _updateService = updateService;
        }

        public SettingsViewModel Create(Func<Task> accountsChanged)
            => new SettingsViewModel(
                _accountService, _themeService, _languageService, new UpdatesViewModel(_updateService), accountsChanged);
    }
}
