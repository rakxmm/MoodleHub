using MoodleHub.Desktop.ViewModels;

namespace MoodleHub.Desktop.Tests
{
    internal class FakeNavigator : INavigator
    {
        public void OpenCourse(CourseLink course, CourseTab? tab = null)
        {
        }

        public void OpenActivity(ActivityLink activity)
        {
        }
    }
}
