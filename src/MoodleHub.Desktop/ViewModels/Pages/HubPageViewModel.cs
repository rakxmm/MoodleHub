using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>
    /// Base of pages that show one list from all instances. A page only says where the items come from
    /// and how they look as rows.
    /// </summary>
    public abstract partial class HubPageViewModel<TItem, TRow> : PageViewModel where TItem : IHubItem
    {
        private readonly HubList<TItem> _items = new();
        private readonly ChangeDetector _changes = new();

        [ObservableProperty]
        private IReadOnlyList<TRow> _rows = [];

        public bool IsEmpty => IsReady && Rows.Count == 0;

        public abstract string EmptyText { get; }

        /// <summary>A line above the rows, empty for none.</summary>
        public virtual string Summary => "";

        protected abstract Task<HubResult<TItem>> GetItemsAsync(CancellationToken ct);

        protected abstract IReadOnlyList<TRow> ToRows(IReadOnlyList<TItem> items);

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            var result = await BackgroundQuery.RunAsync(() => GetItemsAsync(ct), ct);
            _items.Update(result);

            var rows = ToRows(_items.Items);
            if (_changes.IsNew(new { _items.Items, rows }))
                Rows = rows;

            return Notice.From(result.Errors);
        }

        protected void Clear()
        {
            _items.Clear();
            _changes.Reset();
            Rows = [];
            IsReady = false;
            ScrollOffset = 0;
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.PropertyName == nameof(Rows) || e.PropertyName == nameof(IsReady))
            {
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(Summary));
            }
        }
    }
}
