using CommunityToolkit.Mvvm.ComponentModel;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One page in the sidebar.</summary>
    public partial class NavItem : ObservableObject
    {
        [ObservableProperty]
        private bool _isSelected;

        public NavItem(string glyph, PageViewModel page)
        {
            Glyph = glyph;
            Page = page;
        }

        public string Glyph { get; }

        public PageViewModel Page { get; }

        public string Title => Page.Title;
    }
}
