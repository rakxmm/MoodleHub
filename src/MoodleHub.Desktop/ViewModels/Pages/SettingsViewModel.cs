using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public partial class SettingsViewModel : PageViewModel
    {
        private readonly AccountService _accountService;
        private readonly ThemeService _themeService;
        private readonly Func<Task> _accountsChanged;

        [ObservableProperty]
        private IReadOnlyList<AccountViewModel> _accounts = [];

        public SettingsViewModel(AccountService accountService, ThemeService themeService, Func<Task> accountsChanged)
        {
            _accountService = accountService;
            _themeService = themeService;
            _accountsChanged = accountsChanged;
            NewAccount = new NewAccountViewModel(accountService, accountsChanged);
            themeService.Changed += () => OnPropertyChanged(nameof(ThemeIndex));
        }

        public override string Title => "Nastavenia";

        public NewAccountViewModel NewAccount { get; }

        /// <summary>Index in the Automaticky / Svetlý / Tmavý switch, same order as <see cref="AppTheme"/>.</summary>
        public int ThemeIndex
        {
            get => (int)_themeService.Theme;
            set
            {
                if (value >= 0 && value != ThemeIndex)
                    _themeService.Set((AppTheme)value);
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

        private AccountViewModel GetAccount(InstanceStatus status)
        {
            var account = Accounts.FirstOrDefault(x => x.Name == status.Name)
                ?? new AccountViewModel(_accountService, status.Name, status.BaseUrl, _accountsChanged);

            account.Show(status);
            return account;
        }
    }
}
