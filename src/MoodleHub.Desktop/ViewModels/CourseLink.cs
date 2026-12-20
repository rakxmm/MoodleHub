using CommunityToolkit.Mvvm.ComponentModel;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>A course in the sidebar and on the overview.</summary>
    public partial class CourseLink : ObservableObject
    {
        private static readonly string[] Colors =
            ["#3478F6", "#E8833A", "#2E9E5B", "#AF52DE", "#E0457B", "#1F95AD", "#5E5CE6", "#D9443F"];

        [ObservableProperty]
        private bool _isSelected;

        public CourseLink(string instance, long id, string name)
        {
            Instance = instance;
            Id = id;
            Name = name;
            Monogram = GetMonogram(name);
            Color = Colors[id % Colors.Length];
        }

        public string Instance { get; }

        public long Id { get; }

        public string Name { get; }

        public string Monogram { get; }

        public string Color { get; private set; }

        public string? Url { get; init; }

        public string Subtitle { get; init; } = "";

        /// <summary>Position in the list, so neighbours never have the same colour.</summary>
        public int Number
        {
            init => Color = Colors[value % Colors.Length];
        }

        /// <summary>The address of another page of this Moodle. The course is at {base}/course/view.php.</summary>
        public string? GetUrl(string path)
            => Url == null ? null : new Uri(new Uri(Url), $"../{path}").AbsoluteUri;

        public bool IsSame(CourseLink? other)
            => other != null && other.Instance == Instance && other.Id == Id;

        // First letters of the first two words that start with a letter
        private static string GetMonogram(string name)
        {
            var letters = name
                .Split([' ', '-', '_', '/', '('], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x[0])
                .Where(char.IsLetter)
                .Take(2);
            return string.Concat(letters).ToUpper(Strings.Current.Culture);
        }
    }
}
