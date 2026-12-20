using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.ViewModels
{
    public class DeadlinesViewModel : HubPageViewModel<HubDeadline, RowGroup<DeadlineRow>>
    {
        private const int Days = 365;

        private readonly MoodleHubService _hub;
        private readonly DeadlineRowFactory _rowFactory;

        public DeadlinesViewModel(MoodleHubService hub, DeadlineRowFactory rowFactory)
        {
            _hub = hub;
            _rowFactory = rowFactory;
        }

        public override string Title => Strings.Current.Deadlines;

        public override string EmptyText => Strings.Current.NoDeadlines;

        protected override async Task<HubResult<HubDeadline>> GetItemsAsync(CancellationToken ct)
            => await _hub.GetDeadlinesAsync(DateTimeOffset.Now, DateTimeOffset.Now.AddDays(Days), ct);

        protected override IReadOnlyList<RowGroup<DeadlineRow>> ToRows(IReadOnlyList<HubDeadline> items)
            => _rowFactory.CreateUpcoming(items)
                .GroupBy(x => GetGroupTitle(x.DaysLeft))
                .Select(x => new RowGroup<DeadlineRow>(x.Key, x.ToList()))
                .ToList();

        private static string GetGroupTitle(double daysLeft)
            => daysLeft switch
            {
                <= 7 => Strings.Current.InWeek,
                <= 30 => Strings.Current.InMonth,
                _ => Strings.Current.Later,
            };
    }
}
