namespace MoodleHub.Desktop.ViewModels
{
    public interface INavigator
    {
        /// <param name="tab">Null keeps the tab that was open in the course the last time.</param>
        void OpenCourse(CourseLink course, CourseTab? tab = null);

        /// <summary>In the app when it has a page for this type, otherwise in the browser.</summary>
        void OpenActivity(ActivityLink activity);
    }
}
