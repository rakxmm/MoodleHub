using System.Windows.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One Moodle in the settings.</summary>
    public partial class AccountViewModel : ActionViewModel
    {
        private readonly AccountService _accountService;
        private readonly Func<Task> _accountsChanged;

        [ObservableProperty]
        private bool _isLoggedIn;

        [ObservableProperty]
        private bool _isRemovable;

        [ObservableProperty]
        private string _status = "";

        [ObservableProperty]
        private string _username = "";

        public AccountViewModel(AccountService accountService, string name, string baseUrl, Func<Task> accountsChanged)
        {
            _accountService = accountService;
            _accountsChanged = accountsChanged;
            Name = name;
            BaseUrl = baseUrl;
        }

        public string Name { get; }

        public string BaseUrl { get; }

        public void Show(InstanceStatus status)
        {
            // An unavailable server still has a stored token, so logging in again would not help
            IsLoggedIn = status.Login == LoginState.LoggedIn || status.Login == LoginState.Unavailable;
            IsRemovable = status.Removable;
            Status = status.Login switch
            {
                LoginState.LoggedIn => $"Prihlásený ako {status.Site?.FullName}",
                LoginState.TokenInvalid => "Prihlásenie vypršalo, prihlás sa znova",
                LoginState.Unavailable => "Moodle je teraz nedostupný",
                _ => "Neprihlásený",
            };
        }

        // Takes the PasswordBox itself, because WPF keeps passwords out of bindings on purpose
        [RelayCommand]
        private async Task LoginAsync(PasswordBox passwordBox)
        {
            var username = Username.Trim();
            var password = passwordBox.Password;
            if (username == "" || password == "")
            {
                Error = "Vyplň meno aj heslo.";
                return;
            }

            await RunAsync(async () =>
            {
                // Asked first, so the password is never sent to a site that cannot use it
                var config = await Task.Run(() => _accountService.GetPublicConfigAsync(Name));
                AccountService.CheckPasswordLogin(config);

                await Task.Run(() => _accountService.LoginAsync(Name, username, password));
                passwordBox.Clear();
                await _accountsChanged();
            });
        }

        [RelayCommand]
        private async Task LogoutAsync()
            => await RunAsync(async () =>
            {
                await _accountService.LogoutAsync(Name);
                await _accountsChanged();
            });

        [RelayCommand]
        private async Task RemoveAsync()
            => await RunAsync(async () =>
            {
                await _accountService.RemoveInstanceAsync(Name);
                await _accountsChanged();
            });
    }
}
