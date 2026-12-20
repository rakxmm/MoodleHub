using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Like Moodle's dashboard: what is due next and all courses.</summary>
    public partial class OverviewViewModel : HubPageViewModel<HubDeadline, DeadlineRow>
    {
        private const int Days = 30;
        private const int MaxDeadlines = 4;

        private readonly MoodleHubService _hub;
        private readonly INavigator _navigator;
        private readonly DeadlineRowFactory _rowFactory;

        public OverviewViewModel(MoodleHubService hub, CourseCatalog catalog, INavigator navigator, DeadlineRowFactory rowFactory)
        {
            _hub = hub;
            _rowFactory = rowFactory;
            _navigator = navigator;
            Catalog = catalog;
        }

        public CourseCatalog Catalog { get; }

        public override string Title => Strings.Current.Overview;

        public override string EmptyText => Strings.Current.NoDeadlinesSoon;

        protected override async Task<HubResult<HubDeadline>> GetItemsAsync(CancellationToken ct)
            => await _hub.GetDeadlinesAsync(DateTimeOffset.Now, DateTimeOffset.Now.AddDays(Days), ct);

        protected override IReadOnlyList<DeadlineRow> ToRows(IReadOnlyList<HubDeadline> items)
            => _rowFactory.CreateUpcoming(items).Take(MaxDeadlines).ToList();

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            var notices = await Task.WhenAll(Catalog.LoadAsync(ct), base.LoadCoreAsync(ct));
            return Notice.Combine(notices);
        }

        [RelayCommand]
        private void OpenCourse(CourseLink course) => _navigator.OpenCourse(course);
    }
}
