using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>One course with its tabs. Only the open tab is loaded.</summary>
    public partial class CourseViewModel : PageViewModel
    {
        private readonly CoursePart[] _parts;

        /// <summary>Same order as <see cref="CourseTab"/>.</summary>
        [ObservableProperty]
        private int _tabIndex;

        public CourseViewModel(MoodleHubService hub, ContentItemFactory itemFactory, CourseLink course, INavigator navigator)
        {
            Course = course;
            Contents = new CourseContents(hub, itemFactory, course);
            Assignments = new CourseAssignments(hub, course, navigator);
            Grades = new CourseGrades(hub, course);
            _parts = [Contents, Assignments, Grades];
        }

        public override CourseLink Course { get; }

        public CourseContents Contents { get; }

        public CourseAssignments Assignments { get; }

        public CourseGrades Grades { get; }

        public override string Title => Course.Name;

        protected override bool HasData => _parts[TabIndex].HasData;

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            await _parts[TabIndex].LoadAsync(ct);
            return null;
        }

        partial void OnTabIndexChanged(int value)
        {
            Notice = null;
            _ = LoadAsync(restart: true);
        }

        [RelayCommand]
        private void OpenInMoodle() => Browser.Open(Course.Url);
    }
}
