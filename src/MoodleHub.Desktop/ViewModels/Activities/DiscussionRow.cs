using CommunityToolkit.Mvvm.Input;

namespace MoodleHub.Desktop.ViewModels
{
    /// <param name="Replies">Empty when nobody has replied.</param>
    public record DiscussionRow(string Name, string Detail, string Replies, bool IsPinned, IRelayCommand OpenCommand);
}
