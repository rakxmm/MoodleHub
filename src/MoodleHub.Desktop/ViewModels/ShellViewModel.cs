using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;
using MoodleHub.Desktop.Updates;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The window: sidebar, search field and the current page.</summary>
    public partial class ShellViewModel : ObservableObject, INavigator
    {
        private const int MinSearchLength = 2;

        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;
        private readonly SettingsViewModelFactory _settingsFactory;
        private readonly ThemeService _themeService;
        private readonly Dictionary<(string Instance, long Id), CourseViewModel> _courses = [];
        private readonly Dictionary<(string Instance, string Type, long Id), ActivityViewModel> _activities = [];

        private SearchViewModel _search;

        [ObservableProperty]
        private PageViewModel? _current;

        [ObservableProperty]
        private string _searchText = "";

        [ObservableProperty]
        private IReadOnlyList<NavItem> _pages;

        [ObservableProperty]
        private NavItem _settings;

        public ShellViewModel(
            MoodleHubService hub,
            CourseCatalog catalog,
            FileOpener fileOpener,
            SettingsViewModelFactory settingsFactory,
            ThemeService themeService,
            LanguageService languageService)
        {
            _hub = hub;
            _itemFactory = new ContentItemFactory(fileOpener, this);
            _settingsFactory = settingsFactory;
            _themeService = themeService;
            Catalog = catalog;

            _search = new SearchViewModel(hub, _itemFactory, catalog);
            _pages = CreatePages();
            _settings = CreateSettings();

            languageService.Changed += OnLanguageChanged;
            themeService.Changed += () =>
            {
                OnPropertyChanged(nameof(ThemeGlyph));
                OnPropertyChanged(nameof(ThemeHint));
            };
        }

        public CourseCatalog Catalog { get; }

        public string ThemeGlyph => _themeService.IsDark ? "\uE706" : "\uE708";

        public string ThemeHint => _themeService.IsDark ? Strings.Current.UseLightMode : Strings.Current.UseDarkMode;

        public string Version => InstalledApp.Current.VersionText;

        private PageViewModel Overview => Pages[0].Page;

        public async Task StartAsync()
        {
            Current = Overview;
            await Overview.LoadAsync();

            // First start: there is nothing to show before logging in
            var needsLogin = Overview.Notice?.LoginRequired == true && Catalog.Courses.Count == 0;
            if (needsLogin && Current == Overview)
                Open(Settings);

            await PreloadCoursesAsync();
        }

        public void OpenCourse(CourseLink course, CourseTab? tab = null)
        {
            var page = GetCoursePage(course);
            if (tab != null)
                page.TabIndex = (int)tab;

            Show(page);
        }

        public void OpenActivity(ActivityLink activity)
        {
            var key = (activity.Course.Instance, activity.Type, activity.Id);
            if (!_activities.TryGetValue(key, out var page))
            {
                page = CreateActivityPage(activity);
                if (page == null)
                {
                    Browser.Open(activity.Url);
                    return;
                }
                _activities[key] = page;
            }
            Show(page);
        }

        partial void OnCurrentChanged(PageViewModel? value)
        {
            foreach (var item in Pages.Append(Settings))
                item.IsSelected = item.Page == value;

            Catalog.Select(value?.Course);
        }

        /// <summary>Null when the app has no page for this type.</summary>
        private ActivityViewModel? CreateActivityPage(ActivityLink activity)
            => activity switch
            {
                // Moodle did not say which one it is
                { Id: 0 } => null,
                { Type: ActivityTypes.Assignment } => new AssignmentViewModel(_hub, _itemFactory, activity, this),
                { Type: ActivityTypes.Forum } => new ForumViewModel(_hub, activity, this),
                { Type: ActivityTypes.Discussion } => new DiscussionViewModel(_hub, _itemFactory, activity, this),
                _ => null,
            };

        private CourseViewModel GetCoursePage(CourseLink course)
        {
            var key = (course.Instance, course.Id);
            if (!_courses.TryGetValue(key, out var page))
            {
                page = new CourseViewModel(_hub, _itemFactory, course, this);
                _courses[key] = page;
            }
            return page;
        }

        /// <summary>
        /// Loads the contents of all courses in the background, so they open at once. One after another,
        /// to leave room for what the user opens meanwhile.
        /// </summary>
        private async Task PreloadCoursesAsync()
        {
            var pages = Pages;
            foreach (var course in Catalog.Courses.ToList())
            {
                // The user opened it already
                if (_courses.ContainsKey((course.Instance, course.Id)))
                    continue;

                await GetCoursePage(course).LoadAsync();

                // The accounts or the language changed, so a new preload has started
                if (Pages != pages)
                    return;
            }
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
            Catalog.Clear();
            ResetPages();
            await Task.WhenAll(Settings.Page.LoadAsync(refresh: true), Overview.LoadAsync());
            _ = PreloadCoursesAsync();
        }

        // The pages hold ready-made texts, so they are created again in the new language
        private async void OnLanguageChanged()
        {
            OnPropertyChanged(nameof(ThemeHint));
            OnPropertyChanged(nameof(Version));
            ResetPages();

            // The settings stay: their language switch is still bound to them, a new page would leave it bound to the old one
            Settings = new NavItem(Settings.Glyph, Settings.Page);
            Open(Settings);
            await Overview.LoadAsync();
            await PreloadCoursesAsync();
        }

        private void ResetPages()
        {
            _courses.Clear();
            _activities.Clear();
            _search = new SearchViewModel(_hub, _itemFactory, Catalog);
            Pages = CreatePages();
        }

        private NavItem CreateSettings()
            => new NavItem("\uE713", _settingsFactory.Create(ReloadAccountsAsync));

        private IReadOnlyList<NavItem> CreatePages()
        {
            var deadlines = new DeadlineRowFactory(Catalog, this);
            return
            [
                new NavItem("\uE80F", new OverviewViewModel(_hub, Catalog, this, deadlines)),
                new NavItem("\uE787", new DeadlinesViewModel(_hub, deadlines)),
                new NavItem("\uE9F9", new GradesViewModel(_hub, Catalog, this)),
            ];
        }
    }
}
