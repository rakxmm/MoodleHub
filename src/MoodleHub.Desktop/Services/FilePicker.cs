using Microsoft.Win32;

namespace MoodleHub.Desktop.Services
{
    public static class FilePicker
    {
        /// <summary>Paths of the files the user chose, none when they closed the dialog.</summary>
        public static IReadOnlyList<string> Choose(string title)
        {
            var dialog = new OpenFileDialog { Title = title, Multiselect = true };
            return dialog.ShowDialog() == true ? dialog.FileNames : [];
        }
    }
}
