using System.Collections.ObjectModel;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The courses of all instances, shared by the sidebar and the pages.</summary>
    public class CourseCatalog
    {
        private readonly MoodleHubService _hub;
        private readonly HubList<HubCourse> _items = new();
        private readonly ChangeDetector _changes = new();

        public CourseCatalog(MoodleHubService hub)
        {
            _hub = hub;
        }

        public ObservableCollection<CourseLink> Courses { get; } = [];

        public CourseLink? Find(string instance, long id)
            => Courses.FirstOrDefault(x => x.Instance == instance && x.Id == id);

        /// <summary>Something may belong to an old course that is no longer in the list.</summary>
        public CourseLink FindOrCreate(string instance, long id, string? name)
            => Find(instance, id) ?? new CourseLink(instance, id, name ?? Strings.Current.UnknownCourse(id));

        public void Select(CourseLink? course)
        {
            foreach (var item in Courses)
                item.IsSelected = item.IsSame(course);
        }

        public async Task<Notice?> LoadAsync(CancellationToken ct)
        {
            var result = await BackgroundQuery.RunAsync(() => _hub.GetCoursesAsync(ct), ct);
            _items.Update(result);

            // The last access changes with every visit and is not shown
            if (_changes.IsNew(_items.Items.Select(x => x with { LastAccess = null })))
                Show(_items.Items);

            return Notice.From(result.Errors);
        }

        /// <summary>After a login or logout the old courses belong to someone else.</summary>
        public void Clear() => _items.Clear();

        private void Show(IReadOnlyList<HubCourse> courses)
        {
            var selected = Courses.FirstOrDefault(x => x.IsSelected);
            var hasMoreInstances = courses.Select(x => x.Instance).Distinct().Count() > 1;

            Courses.Clear();
            foreach (var course in courses)
            {
                Courses.Add(new CourseLink(course.Instance, course.Id, course.FullName)
                {
                    Number = Courses.Count,
                    Url = course.Url,
                    Subtitle = Text.Join(hasMoreInstances ? course.Instance : "", course.ShortName),
                });
            }
            Select(selected);
        }
    }
}
