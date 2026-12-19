using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.ViewModels
{
    public class DeadlinesViewModel : HubPageViewModel<HubDeadline, RowGroup<DeadlineRow>>
    {
        private const int Days = 365;

        private readonly MoodleHubService _hub;

        public DeadlinesViewModel(MoodleHubService hub)
        {
            _hub = hub;
        }

        public override string Title => "Termíny";

        public override string EmptyText => "Nemáš žiadne termíny. Užívaj si to.";

        protected override async Task<HubResult<HubDeadline>> GetItemsAsync(CancellationToken ct)
            => await _hub.GetDeadlinesAsync(DateTimeOffset.Now, DateTimeOffset.Now.AddDays(Days), ct);

        protected override IReadOnlyList<RowGroup<DeadlineRow>> ToRows(IReadOnlyList<HubDeadline> items)
            => DeadlineRow.FromUpcoming(items)
                .GroupBy(x => GetGroupTitle(x.DaysLeft))
                .Select(x => new RowGroup<DeadlineRow>(x.Key, x.ToList()))
                .ToList();

        private static string GetGroupTitle(double daysLeft)
            => daysLeft switch
            {
                <= 7 => "Najbližších 7 dní",
                <= 30 => "Do mesiaca",
                _ => "Neskôr",
            };
    }
}
