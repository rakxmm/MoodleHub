using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public partial class SettingsViewModel : PageViewModel
    {
        private readonly AccountService _accountService;
        private readonly ThemeService _themeService;
        private readonly LanguageService _languageService;
        private readonly Func<Task> _accountsChanged;

        [ObservableProperty]
        private IReadOnlyList<AccountViewModel> _accounts = [];

        public SettingsViewModel(
            AccountService accountService,
            ThemeService themeService,
            LanguageService languageService,
            UpdatesViewModel updates,
            Func<Task> accountsChanged)
        {
            _accountService = accountService;
            _themeService = themeService;
            _languageService = languageService;
            _accountsChanged = accountsChanged;
            Updates = updates;
            NewAccount = new NewAccountViewModel(accountService, accountsChanged);
            themeService.Changed += () => OnPropertyChanged(nameof(ThemeIndex));
            languageService.Changed += OnLanguageChanged;
        }

        public override string Title => Strings.Current.Settings;

        public NewAccountViewModel NewAccount { get; }

        public UpdatesViewModel Updates { get; }

        /// <summary>Index in the switch, same order as <see cref="AppTheme"/>.</summary>
        public int ThemeIndex
        {
            get => (int)_themeService.Theme;
            set
            {
                if (value >= 0 && value != ThemeIndex)
                    _themeService.Set((AppTheme)value);
            }
        }

        /// <summary>Index in the switch, same order as <see cref="AppLanguage"/>.</summary>
        public int LanguageIndex
        {
            get => (int)_languageService.Language;
            set
            {
                if (value >= 0 && value != LanguageIndex)
                    _languageService.Set((AppLanguage)value);
            }
        }

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            var statuses = await BackgroundQuery.RunAsync(() => _accountService.GetInstancesAsync(ct), ct);
            var accounts = statuses.Select(GetAccount).ToList();

            // Drawing the same accounts again would delete a password that is just being typed
            if (!accounts.SequenceEqual(Accounts))
                Accounts = accounts;

            return null;
        }

        // The accounts get their texts again when the page is loaded
        private void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(Title));
            Updates.Translate();
        }

        private AccountViewModel GetAccount(InstanceStatus status)
        {
            var account = Accounts.FirstOrDefault(x => x.Name == status.Name)
                ?? new AccountViewModel(_accountService, status.Name, status.BaseUrl, _accountsChanged);

            account.Show(status);
            return account;
        }
    }
}
