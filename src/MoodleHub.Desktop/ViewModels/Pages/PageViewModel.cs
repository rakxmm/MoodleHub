using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>
    /// Base of all pages. A page keeps what it has shown: opening it again shows the old data at once
    /// and asks Moodle in the background.
    /// </summary>
    public abstract partial class PageViewModel : ObservableObject
    {
        private CancellationTokenSource? _loading;

        /// <summary>The user is waiting: first load or a manual refresh. Background updates do not set it.</summary>
        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private Notice? _notice;

        /// <summary>Everything was loaded, so an empty list really means that there is nothing.</summary>
        [ObservableProperty]
        private bool _isReady;

        public abstract string Title { get; }

        /// <summary>The course to highlight in the sidebar.</summary>
        public virtual CourseLink? Course => null;

        /// <summary>Where the user was on the page, kept by the window.</summary>
        public double ScrollOffset { get; set; }

        protected virtual bool HasData { get; private set; }

        /// <param name="refresh">The user asked for it, so show the progress.</param>
        /// <param name="restart">Replace a running load instead of waiting for it.</param>
        public async Task LoadAsync(bool refresh = false, bool restart = false)
        {
            if (_loading != null && !refresh && !restart)
                return;

            _loading?.Cancel();
            var loading = new CancellationTokenSource();
            _loading = loading;
            IsLoading = refresh || !HasData;

            Notice? notice;
            try
            {
                notice = await LoadCoreAsync(loading.Token);
                HasData = true;
            }
            catch (Exception e)
            {
                // Old data stay on the screen, only the notice says that they could not be updated
                notice = Notice.From(e);
            }

            // A newer load has started meanwhile, it takes care of the rest
            if (_loading != loading)
                return;

            _loading = null;
            IsLoading = false;
            Notice = notice;
            IsReady = notice == null;
        }

        /// <summary>Loads and shows the data; returns what went wrong for some of the instances.</summary>
        protected abstract Task<Notice?> LoadCoreAsync(CancellationToken ct);
    }
}
