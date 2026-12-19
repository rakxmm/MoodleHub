using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public partial class CourseGrades : DataCoursePart<GradeItem, GradeItemRow>
    {
        private const string CourseTotal = "course";
        private const string CategoryTotal = "category";

        private readonly MoodleHubService _hub;

        /// <summary>The teacher does not show the grades, which is not an error.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(EmptyText))]
        private bool _areHidden;

        public CourseGrades(MoodleHubService hub, CourseLink course) : base(course)
        {
            _hub = hub;
        }

        public override string EmptyText => AreHidden
            ? Strings.Current.GradesHidden
            : Strings.Current.NoCourseGrades;

        protected override async Task<IReadOnlyList<GradeItem>> GetDataAsync(CancellationToken ct)
        {
            try
            {
                var items = await _hub.GetCourseGradesAsync(Course.Instance, Course.Id, ct);
                AreHidden = false;
                return items;
            }
            catch (MoodleAccessDeniedException)
            {
                AreHidden = true;
                return [];
            }
        }

        protected override IReadOnlyList<GradeItemRow> ToRows(IReadOnlyList<GradeItem> data)
            => data.Select(ToRow).ToList();

        private static GradeItemRow ToRow(GradeItem item)
            => new GradeItemRow(
                GetName(item),
                Text.FromHtml(item.Feedback),
                GetGrade(item),
                item.ItemType == CourseTotal || item.ItemType == CategoryTotal);

        private static string GetName(GradeItem item)
        {
            var name = Text.FromHtml(item.ItemName);
            if (name != "")
                return name;

            return item.ItemType == CourseTotal ? Strings.Current.CourseTotal : Strings.Current.CategoryTotal;
        }

        private static string GetGrade(GradeItem item)
        {
            var grade = Text.Grade(item.GradeFormatted);
            if (grade == Text.NoValue || item.GradeMax == null)
                return grade;

            return $"{grade} / {item.GradeMax.Value.ToString("0.##", Strings.Current.Culture)}";
        }
    }
}
