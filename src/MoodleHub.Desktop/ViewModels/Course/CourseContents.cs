using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class CourseContents : DataCoursePart<CourseSection, SectionRow>
    {
        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;

        public CourseContents(MoodleHubService hub, ContentItemFactory itemFactory, CourseLink course) : base(course)
        {
            _hub = hub;
            _itemFactory = itemFactory;
        }

        public override string EmptyText => Strings.Current.NoContents;

        protected override async Task<IReadOnlyList<CourseSection>> GetDataAsync(CancellationToken ct)
            => await _hub.GetCourseContentsAsync(Course.Instance, Course.Id, refresh: true, ct);

        protected override IReadOnlyList<SectionRow> ToRows(IReadOnlyList<CourseSection> data)
            => data.Select(ToRow).Where(x => x.Items.Count > 0).ToList();

        private SectionRow ToRow(CourseSection section)
        {
            var title = Text.FromHtml(section.Name);
            var items = section.Modules.SelectMany(x => _itemFactory.Create(Course.Instance, Course.Name, x)).ToList();

            // What the user collapsed stays collapsed after an update
            var old = Rows.FirstOrDefault(x => x.Title == title);
            return new SectionRow(title, items) { IsExpanded = old?.IsExpanded ?? true };
        }
    }
}
