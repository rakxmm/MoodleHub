using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Updates;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The version of the app in the settings.</summary>
    public class UpdatesViewModel : ObservableObject
    {
        private const int On = 0;
        private const int Off = 1;

        private readonly UpdateService _updateService;

        public UpdatesViewModel(UpdateService updateService)
        {
            _updateService = updateService;
            _updateService.PropertyChanged += (_, _) => OnPropertyChanged(nameof(Status));
        }

        public string Version => Strings.Current.Version(_updateService.CurrentVersion.ToString(3));

        public string Status => _updateService.ReadyVersion == null
            ? Strings.Current.UpdatesExplained
            : Strings.Current.UpdateReady(_updateService.ReadyVersion.ToString());

        /// <summary>Index in the Zapnuté / Vypnuté switch.</summary>
        public int SwitchIndex
        {
            get => _updateService.IsEnabled ? On : Off;
            set
            {
                if (value >= 0 && value != SwitchIndex)
                    _updateService.IsEnabled = value == On;
            }
        }
    }
}
