using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>A reply to one post. Nothing is published before the user sends it.</summary>
    public partial class ReplyViewModel : ActionViewModel
    {
        private readonly Func<string, Task> _send;
        private readonly Func<Task> _reload;

        [ObservableProperty]
        private bool _isOpen;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(SendCommand))]
        private string _message = "";

        public ReplyViewModel(Func<string, Task> send, Func<Task> reload)
        {
            _send = send;
            _reload = reload;
        }

        private bool CanSend => !string.IsNullOrWhiteSpace(Message);

        [RelayCommand]
        private void Open() => IsOpen = true;

        [RelayCommand]
        private void Cancel()
        {
            IsOpen = false;
            Message = "";
            Error = null;
        }

        [RelayCommand(CanExecute = nameof(CanSend))]
        private async Task SendAsync()
        {
            await RunAsync(() => Task.Run(() => _send(Message)));
            if (Error != null)
                return;

            Cancel();
            await _reload();
        }
    }
}
