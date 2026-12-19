using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Something with a button: runs the action and shows what went wrong next to it.</summary>
    public abstract partial class ActionViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string? _error;

        protected async Task RunAsync(Func<Task> action)
        {
            IsBusy = true;
            Error = null;
            try
            {
                await action();
            }
            catch (Exception e)
            {
                Error = Messages.For(e);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
