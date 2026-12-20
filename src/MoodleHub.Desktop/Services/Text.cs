using System.Net;
using System.Text.RegularExpressions;
using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Formatting of values and plain text out of Moodle's HTML.</summary>
    public static class Text
    {
        public const string NoValue = "–";

        private const string BlockTags = @"</?(p|div|br|li|ul|ol|h\d|tr|td|th|table)\b[^>]*>";
        private const string AnyTag = "<[^>]*>";

        public static string FromHtml(string? html)
        {
            // Blocks are separated by a space, inline tags like <b> must not leave one behind
            var text = Regex.Replace(html ?? "", BlockTags, " ", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, AnyTag, "");
            return Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        }

        /// <summary>Longer text, every block of the HTML on its own line.</summary>
        public static string Paragraphs(string? html)
        {
            var text = Regex.Replace(html ?? "", @"\s+", " ");
            text = Regex.Replace(text, @"<li\b[^>]*>", "\n• ", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, BlockTags, "\n", RegexOptions.IgnoreCase);

            var lines = text.Split('\n').Select(FromHtml).Where(x => x != "" && x != "•");
            return string.Join('\n', lines);
        }

        public static string TimeLeft(DateTimeOffset due, DateTimeOffset now)
        {
            var left = due - now;
            if (left <= TimeSpan.Zero)
                return Strings.Current.Overdue;

            if (left < TimeSpan.FromHours(1))
                return Strings.Current.InMinutes(Math.Max(1, left.Minutes));

            if (left < TimeSpan.FromDays(1))
                return Strings.Current.InHours(left.Hours);

            var days = (due.LocalDateTime.Date - now.LocalDateTime.Date).Days;
            return days == 1 ? Strings.Current.Tomorrow : Strings.Current.InDays(days);
        }

        public static string DateAndTime(DateTimeOffset time)
            => time.LocalDateTime.ToString(Strings.Current.DateAndTimeFormat, Strings.Current.Culture);

        public static string FileSize(long bytes)
        {
            const int kilobyte = 1024;
            const int megabyte = 1024 * kilobyte;

            if (bytes <= 0)
                return "";

            return bytes < megabyte
                ? $"{Math.Max(1, bytes / kilobyte)} kB"
                : ((double)bytes / megabyte).ToString("0.0", Strings.Current.Culture) + " MB";
        }

        public static string Grade(string? grade)
        {
            // Moodle shows "-" where there is no grade
            var text = FromHtml(grade);
            return text == "" || text == "-" ? NoValue : text;
        }

        /// <summary>Joins the parts that are not empty: "PDF · 1,2 MB".</summary>
        public static string Join(params string?[] parts)
            => string.Join(" · ", parts.Where(x => !string.IsNullOrEmpty(x)));
    }
}
