using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Tests
{
    public class LanguageTests
    {
        private readonly Strings _slovak = new SlovakStrings();
        private readonly Strings _english = new EnglishStrings();

        [Theory]
        [InlineData(1, "o 1 deň", "in 1 day")]
        [InlineData(3, "o 3 dni", "in 3 days")]
        [InlineData(5, "o 5 dní", "in 5 days")]
        public void Counts_follow_the_grammar(int days, string slovak, string english)
        {
            Assert.Equal(slovak, _slovak.InDays(days));
            Assert.Equal(english, _english.InDays(days));
        }

        [Fact]
        public void Every_text_is_filled_in()
        {
            var texts = typeof(Strings).GetProperties().Where(x => x.PropertyType == typeof(string)).ToList();

            Assert.NotEmpty(texts);
            Assert.All(texts, x => Assert.NotEqual("", x.GetValue(_slovak)));
            Assert.All(texts, x => Assert.NotEqual("", x.GetValue(_english)));
        }
    }
}
