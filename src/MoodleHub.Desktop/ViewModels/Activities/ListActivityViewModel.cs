using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Base of activities that are one list. They only say where the data come from and how they look as rows.</summary>
    public abstract partial class ListActivityViewModel<TData, TRow> : ActivityViewModel
    {
        private readonly ChangeDetector _changes = new();

        [ObservableProperty]
        private IReadOnlyList<TRow> _rows = [];

        protected ListActivityViewModel(ActivityLink link, INavigator navigator) : base(link, navigator)
        {
        }

        public bool IsEmpty => IsReady && Rows.Count == 0;

        public abstract string EmptyText { get; }

        protected abstract Task<IReadOnlyList<TData>> GetDataAsync(CancellationToken ct);

        protected abstract IReadOnlyList<TRow> ToRows(IReadOnlyList<TData> data);

        protected override async Task<Notice?> LoadCoreAsync(CancellationToken ct)
        {
            var data = await BackgroundQuery.RunAsync(() => GetDataAsync(ct), ct);
            if (_changes.IsNew(data))
                Rows = ToRows(data);

            return null;
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.PropertyName == nameof(Rows) || e.PropertyName == nameof(IsReady))
                OnPropertyChanged(nameof(IsEmpty));
        }
    }
}
