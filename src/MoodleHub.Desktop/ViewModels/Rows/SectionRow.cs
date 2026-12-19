using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>A section of a course that can be collapsed.</summary>
    public partial class SectionRow : ObservableObject
    {
        [ObservableProperty]
        [property: JsonIgnore]
        private bool _isExpanded = true;

        public SectionRow(string title, IReadOnlyList<ContentItem> items)
        {
            Title = title;
            Items = items;
        }

        public string Title { get; }

        public IReadOnlyList<ContentItem> Items { get; }
    }
}
