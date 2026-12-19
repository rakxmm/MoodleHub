using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.Tests
{
    public class TextTests
    {
        [Theory]
        [InlineData(-1, "po termíne")]
        [InlineData(1, "o 1 minútu")]
        [InlineData(3, "o 3 minúty")]
        [InlineData(45, "o 45 minút")]
        [InlineData(60, "o 1 hodinu")]
        [InlineData(5 * 60, "o 5 hodín")]
        [InlineData(25 * 60, "zajtra")]
        [InlineData(3 * 24 * 60, "o 3 dni")]
        [InlineData(12 * 24 * 60, "o 12 dní")]
        public void Says_how_much_time_is_left(int minutes, string expected)
        {
            var now = new DateTimeOffset(new DateTime(2026, 3, 2, 12, 0, 0, DateTimeKind.Local));

            Assert.Equal(expected, Text.TimeLeft(now.AddMinutes(minutes), now));
        }

        [Theory]
        [InlineData("<p>Prvý</p><p>Druhý &amp; tretí</p>", "Prvý Druhý & tretí")]
        [InlineData("v miestnosti <b>RC009</b>.", "v miestnosti RC009.")]
        [InlineData("a<br>b\r\n  c", "a b c")]
        [InlineData(null, "")]
        public void Turns_html_into_plain_text(string? html, string expected) => Assert.Equal(expected, Text.FromHtml(html));

        [Theory]
        [InlineData("-", "–")]
        [InlineData("", "–")]
        [InlineData("87,50&nbsp;%", "87,50 %")]
        public void Shows_a_dash_for_a_missing_grade(string grade, string expected) => Assert.Equal(expected, Text.Grade(grade));
    }
}
