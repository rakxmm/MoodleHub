using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The form that adds another Moodle.</summary>
    public partial class NewAccountViewModel : ActionViewModel
    {
        private readonly AccountService _accountService;
        private readonly Func<Task> _accountsChanged;

        [ObservableProperty]
        private string _address = "";

        public NewAccountViewModel(AccountService accountService, Func<Task> accountsChanged)
        {
            _accountService = accountService;
            _accountsChanged = accountsChanged;
        }

        [RelayCommand]
        private async Task AddAsync()
            => await RunAsync(async () =>
            {
                var address = Address;
                await Task.Run(() => _accountService.AddInstanceAsync(address));
                Address = "";
                await _accountsChanged();
            });
    }
}
