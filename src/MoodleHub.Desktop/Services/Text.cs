using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Slovak wording and plain text out of Moodle's HTML.</summary>
    public static class Text
    {
        public const string NoValue = "–";

        private const string BlockTags = @"</?(p|div|br|li|ul|ol|h\d|tr|td|th|table)\b[^>]*>";
        private const string AnyTag = "<[^>]*>";

        public static readonly CultureInfo Slovak = CultureInfo.GetCultureInfo("sk-SK");

        public static string FromHtml(string? html)
        {
            // Blocks are separated by a space, inline tags like <b> must not leave one behind
            var text = Regex.Replace(html ?? "", BlockTags, " ", RegexOptions.IgnoreCase);
            text = Regex.Replace(text, AnyTag, "");
            return Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        }

        /// <summary>1 deň, 2 dni, 5 dní</summary>
        public static string Count(int count, string one, string few, string many)
        {
            if (count == 1)
                return $"{count} {one}";

            return count >= 2 && count <= 4 ? $"{count} {few}" : $"{count} {many}";
        }

        public static string TimeLeft(DateTimeOffset due, DateTimeOffset now)
        {
            var left = due - now;
            if (left <= TimeSpan.Zero)
                return "po termíne";

            if (left < TimeSpan.FromHours(1))
                return "o " + Count(Math.Max(1, left.Minutes), "minútu", "minúty", "minút");

            if (left < TimeSpan.FromDays(1))
                return "o " + Count(left.Hours, "hodinu", "hodiny", "hodín");

            var days = (due.LocalDateTime.Date - now.LocalDateTime.Date).Days;
            return days == 1 ? "zajtra" : "o " + Count(days, "deň", "dni", "dní");
        }

        public static string DateAndTime(DateTimeOffset time)
            => time.LocalDateTime.ToString("dddd d. MMMM, H:mm", Slovak);

        public static string FileSize(long bytes)
        {
            const int kilobyte = 1024;
            const int megabyte = 1024 * kilobyte;

            if (bytes <= 0)
                return "";

            return bytes < megabyte
                ? $"{Math.Max(1, bytes / kilobyte)} kB"
                : ((double)bytes / megabyte).ToString("0.0", Slovak) + " MB";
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
