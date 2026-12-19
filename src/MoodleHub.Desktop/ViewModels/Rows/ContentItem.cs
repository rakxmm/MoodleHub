using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One line of course content: a file, a link, an activity or plain text.</summary>
    public partial class ContentItem : ActionViewModel
    {
        private readonly Func<Task>? _open;

        /// <param name="open">Null for a text between activities, there is nothing to open.</param>
        public ContentItem(string title, string detail = "", string glyph = "", Func<Task>? open = null)
        {
            Title = title;
            Detail = detail;
            Glyph = glyph;
            _open = open;
        }

        public string Title { get; }

        public string Detail { get; }

        /// <summary>Character of the Segoe Fluent Icons font.</summary>
        public string Glyph { get; }

        public bool IsText => _open == null;

        [RelayCommand]
        [property: JsonIgnore]
        private async Task OpenAsync()
        {
            if (_open != null)
                await RunAsync(_open);
        }
    }
}
