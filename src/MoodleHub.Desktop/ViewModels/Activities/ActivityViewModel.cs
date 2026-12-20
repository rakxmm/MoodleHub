using CommunityToolkit.Mvvm.Input;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Base of the pages of one activity: the way back and the way to Moodle.</summary>
    public abstract partial class ActivityViewModel : PageViewModel
    {
        private readonly INavigator _navigator;

        protected ActivityViewModel(ActivityLink link, INavigator navigator)
        {
            Link = link;
            _navigator = navigator;
        }

        public override string Title => Link.Name;

        public override CourseLink Course => Link.Course;

        public string BackText => Link.Parent?.Name ?? Course.Name;

        public bool HasUrl => Link.Url != null;

        protected ActivityLink Link { get; }

        protected virtual CourseTab BackTab => CourseTab.Contents;

        [RelayCommand]
        private void OpenInMoodle() => Browser.Open(Link.Url);

        [RelayCommand]
        private void GoBack()
        {
            if (Link.Parent != null)
                _navigator.OpenActivity(Link.Parent);
            else
                _navigator.OpenCourse(Course, BackTab);
        }
    }
}
