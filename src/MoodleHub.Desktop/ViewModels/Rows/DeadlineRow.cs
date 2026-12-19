using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    public class DeadlineRow
    {
        private const double UrgentDays = 2;

        public DeadlineRow(HubDeadline deadline, DateTimeOffset now)
        {
            Day = deadline.Due.LocalDateTime.Day.ToString(Strings.Current.Culture);
            Month = deadline.Due.LocalDateTime.ToString("MMM", Strings.Current.Culture).TrimEnd('.');
            Name = deadline.Name;
            Detail = Text.Join(deadline.CourseName, Text.DateAndTime(deadline.Due));
            TimeLeft = Text.TimeLeft(deadline.Due, now);
            DaysLeft = (deadline.Due - now).TotalDays;
            OpenCommand = new RelayCommand(() => Browser.Open(deadline.Url));
        }

        public string Day { get; }

        public string Month { get; }

        public string Name { get; }

        public string Detail { get; }

        public string TimeLeft { get; }

        public bool IsUrgent => DaysLeft < UrgentDays;

        // Changes all the time, so it must not count as a change of the page
        [JsonIgnore]
        public double DaysLeft { get; }

        [JsonIgnore]
        public IRelayCommand OpenCommand { get; }

        /// <summary>Sorted, and without items that have passed since they were loaded.</summary>
        public static IEnumerable<DeadlineRow> FromUpcoming(IEnumerable<HubDeadline> deadlines)
        {
            var now = DateTimeOffset.Now;
            return deadlines.Where(x => x.Due >= now).OrderBy(x => x.Due).Select(x => new DeadlineRow(x, now));
        }
    }
}
