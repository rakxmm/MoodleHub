using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class GradesViewModel : HubPageViewModel<HubGrade, GradeRow>
    {
        private readonly MoodleHubService _hub;
        private readonly CourseCatalog _catalog;
        private readonly INavigator _navigator;

        public GradesViewModel(MoodleHubService hub, CourseCatalog catalog, INavigator navigator)
        {
            _hub = hub;
            _catalog = catalog;
            _navigator = navigator;
        }

        public override string Title => Strings.Current.Grades;

        public override string EmptyText => Strings.Current.NoGrades;

        protected override async Task<HubResult<HubGrade>> GetItemsAsync(CancellationToken ct)
            => await _hub.GetGradesAsync(ct);

        protected override IReadOnlyList<GradeRow> ToRows(IReadOnlyList<HubGrade> items)
            => items.Select(ToRow).OrderBy(x => x.Name, StringComparer.Create(Strings.Current.Culture, ignoreCase: true)).ToList();

        private GradeRow ToRow(HubGrade grade)
        {
            // A grade may belong to an old course that is no longer in the list
            var course = _catalog.Find(grade.Instance, grade.CourseId)
                ?? new CourseLink(grade.Instance, grade.CourseId, grade.CourseName ?? Strings.Current.UnknownCourse(grade.CourseId));

            return new GradeRow(
                course.Name,
                course.Color,
                course.Monogram,
                Text.Grade(grade.Grade),
                new RelayCommand(() => _navigator.OpenCourse(course, CourseTab.Grades)));
        }
    }
}
