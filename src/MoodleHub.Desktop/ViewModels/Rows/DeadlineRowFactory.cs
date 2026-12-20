using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class DeadlineRowFactory
    {
        private readonly CourseCatalog _catalog;
        private readonly INavigator _navigator;

        public DeadlineRowFactory(CourseCatalog catalog, INavigator navigator)
        {
            _catalog = catalog;
            _navigator = navigator;
        }

        /// <summary>Sorted, and without items that have passed since they were loaded.</summary>
        public IEnumerable<DeadlineRow> CreateUpcoming(IEnumerable<HubDeadline> deadlines)
        {
            var now = DateTimeOffset.Now;
            return deadlines.Where(x => x.Due >= now).OrderBy(x => x.Due).Select(x => new DeadlineRow(x, now, () => Open(x)));
        }

        private void Open(HubDeadline deadline)
        {
            if (deadline.CourseId == null || deadline.ModuleName == null)
            {
                Browser.Open(deadline.Url);
                return;
            }

            var course = _catalog.FindOrCreate(deadline.Instance, deadline.CourseId.Value, deadline.CourseName);
            _navigator.OpenActivity(new ActivityLink(
                course, deadline.ModuleName, deadline.ActivityId, deadline.Name, deadline.Url));
        }
    }
}
