using CommunityToolkit.Mvvm.ComponentModel;

namespace MoodleHub.Desktop.Languages
{
    /// <summary>Holds the chosen language and tells the window when it changes.</summary>
    public partial class Translator : ObservableObject
    {
        [ObservableProperty]
        private Strings _strings = new SlovakStrings();

        public static Translator Instance { get; } = new Translator();
    }
}
