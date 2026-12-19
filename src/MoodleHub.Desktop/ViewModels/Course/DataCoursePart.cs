using CommunityToolkit.Mvvm.ComponentModel;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>
    /// Base of the tabs of a course. A tab only says where its data come from and how they look as rows.
    /// </summary>
    public abstract partial class DataCoursePart<TData, TRow> : CoursePart
    {
        private readonly ChangeDetector _changes = new();

        [ObservableProperty]
        private IReadOnlyList<TRow> _rows = [];

        [ObservableProperty]
        private bool _isEmpty;

        protected DataCoursePart(CourseLink course)
        {
            Course = course;
        }

        public abstract string EmptyText { get; }

        protected CourseLink Course { get; }

        public override async Task LoadAsync(CancellationToken ct)
        {
            var data = await BackgroundQuery.RunAsync(() => GetDataAsync(ct), ct);

            var rows = ToRows(data);
            if (_changes.IsNew(new { data, rows }))
                Rows = rows;

            IsEmpty = rows.Count == 0;
            HasData = true;
        }

        protected abstract Task<IReadOnlyList<TData>> GetDataAsync(CancellationToken ct);

        protected abstract IReadOnlyList<TRow> ToRows(IReadOnlyList<TData> data);
    }
}
