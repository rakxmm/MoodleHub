using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public partial class SearchViewModel : HubPageViewModel<MaterialMatch, RowGroup<ContentItem>>
    {
        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;
        private readonly CourseCatalog _catalog;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Title))]
        private string _query = "";

        public SearchViewModel(MoodleHubService hub, ContentItemFactory itemFactory, CourseCatalog catalog)
        {
            _hub = hub;
            _itemFactory = itemFactory;
            _catalog = catalog;
        }

        public override string Title => Strings.Current.SearchTitle(Query);

        public override string EmptyText => Strings.Current.NothingFound;

        public override string Summary
        {
            get
            {
                var count = Rows.Sum(x => x.Rows.Count);
                return count == 0 ? "" : Strings.Current.Results(count);
            }
        }

        public async Task SearchAsync(string query)
        {
            Clear();
            Query = query;
            await LoadAsync(refresh: true);
        }

        protected override async Task<HubResult<MaterialMatch>> GetItemsAsync(CancellationToken ct)
            => await _hub.SearchMaterialsAsync(Query, ct);

        protected override IReadOnlyList<RowGroup<ContentItem>> ToRows(IReadOnlyList<MaterialMatch> items)
            => items
                .GroupBy(x => (x.Instance, x.CourseId, x.CourseName))
                .Select(x => new RowGroup<ContentItem>(x.Key.CourseName, x.SelectMany(ToItems).ToList()))
                .Where(x => x.Rows.Count > 0)
                .ToList();

        private IEnumerable<ContentItem> ToItems(MaterialMatch match)
        {
            var module = new CourseModule
            {
                Instance = match.ActivityId,
                Name = match.ModuleName,
                ModName = match.ModuleType,
                Url = match.ModuleUrl,
                Contents = match.Files,
            };

            // Texts inside a course cannot be opened, so they are no use as a result
            var course = _catalog.FindOrCreate(match.Instance, match.CourseId, match.CourseName);
            return _itemFactory.Create(course, module).Where(x => !x.IsText);
        }
    }
}
