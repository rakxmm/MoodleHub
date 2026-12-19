using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The window: sidebar, search field and the current page.</summary>
    public partial class ShellViewModel : ObservableObject, INavigator
    {
        private const int MinSearchLength = 2;

        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;
        private readonly ThemeService _themeService;
        private readonly SearchViewModel _search;
        private readonly Dictionary<(string Instance, long Id), CourseViewModel> _courses = [];

        [ObservableProperty]
        private PageViewModel? _current;

        [ObservableProperty]
        private string _searchText = "";

        [ObservableProperty]
        private IReadOnlyList<NavItem> _pages;

        public ShellViewModel(
            MoodleHubService hub,
            AccountService accountService,
            CourseCatalog catalog,
            ContentItemFactory itemFactory,
            ThemeService themeService)
        {
            _hub = hub;
            _itemFactory = itemFactory;
            _themeService = themeService;
            _search = new SearchViewModel(hub, itemFactory);
            _pages = CreatePages(catalog);

            Catalog = catalog;
            Settings = new NavItem("\uE713", new SettingsViewModel(accountService, themeService, ReloadAccountsAsync));

            themeService.Changed += () =>
            {
                OnPropertyChanged(nameof(ThemeGlyph));
                OnPropertyChanged(nameof(ThemeHint));
            };
        }

        public CourseCatalog Catalog { get; }

        public NavItem Settings { get; }

        public string ThemeGlyph => _themeService.IsDark ? "\uE706" : "\uE708";

        public string ThemeHint => _themeService.IsDark ? "Prepnúť na svetlý režim" : "Prepnúť na tmavý režim";

        private PageViewModel Overview => Pages[0].Page;

        public async Task StartAsync()
        {
            Current = Overview;
            await Overview.LoadAsync();

            // First start: there is nothing to show before logging in
            var needsLogin = Overview.Notice?.LoginRequired == true && Catalog.Courses.Count == 0;
            if (needsLogin && Current == Overview)
                Open(Settings);
        }

        public void OpenCourse(CourseLink course, CourseTab? tab = null)
        {
            var key = (course.Instance, course.Id);
            if (!_courses.TryGetValue(key, out var page))
            {
                page = new CourseViewModel(_hub, _itemFactory, course);
                _courses[key] = page;
            }

            if (tab != null)
                page.TabIndex = (int)tab;

            Show(page);
        }

        partial void OnCurrentChanged(PageViewModel? value)
        {
            foreach (var item in Pages.Append(Settings))
                item.IsSelected = item.Page == value;

            Catalog.Select((value as CourseViewModel)?.Course);
        }

        private void Show(PageViewModel page)
        {
            Current = page;
            _ = page.LoadAsync();
        }

        [RelayCommand]
        private void Open(NavItem item) => Show(item.Page);

        [RelayCommand]
        private void OpenPage(string number) => Open(Pages[int.Parse(number) - 1]);

        [RelayCommand]
        private void OpenSettings() => Open(Settings);

        [RelayCommand]
        private void SelectCourse(CourseLink course) => OpenCourse(course);

        [RelayCommand]
        private void ToggleTheme() => _themeService.Set(_themeService.IsDark ? AppTheme.Light : AppTheme.Dark);

        [RelayCommand]
        private async Task RefreshAsync()
        {
            if (Current != null)
                await Current.LoadAsync(refresh: true);
        }

        [RelayCommand]
        private async Task SearchAsync()
        {
            var query = SearchText.Trim();
            if (query.Length < MinSearchLength)
                return;

            Current = _search;
            await _search.SearchAsync(query);
        }

        // After a login or logout everything loaded so far belongs to someone else
        private async Task ReloadAccountsAsync()
        {
            _courses.Clear();
            Catalog.Clear();
            Pages = CreatePages(Catalog);
            await Task.WhenAll(Settings.Page.LoadAsync(refresh: true), Overview.LoadAsync());
        }

        private IReadOnlyList<NavItem> CreatePages(CourseCatalog catalog)
        => [
            new NavItem("\uE80F", new OverviewViewModel(_hub, catalog, this)),
            new NavItem("\uE787", new DeadlinesViewModel(_hub)),
            new NavItem("\uE9F9", new GradesViewModel(_hub, catalog, this)),
        ];
    }
}
