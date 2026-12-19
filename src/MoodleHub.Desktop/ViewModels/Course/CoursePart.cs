using CommunityToolkit.Mvvm.ComponentModel;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One tab of a course.</summary>
    public abstract class CoursePart : ObservableObject
    {
        public bool HasData { get; protected set; }

        public abstract Task LoadAsync(CancellationToken ct);
    }
}
