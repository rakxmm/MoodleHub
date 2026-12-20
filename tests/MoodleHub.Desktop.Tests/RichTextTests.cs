using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.Tests
{
    public class RichTextTests
    {
        [Fact]
        public void Links_stay_in_the_text()
        {
            var parts = RichText.FromHtml(
                """<p>See <a class="x" href="https://a.test/?a=1&amp;b=2">the <b>page</b></a>, please.</p><p>Or https://b.test/c.</p>""");

            Assert.Equal(
                [new("See "), new("the page", "https://a.test/?a=1&b=2"), new(", please.\nOr "), new("https://b.test/c", "https://b.test/c"), new(".")],
                parts);
        }

        [Theory]
        [InlineData("""<a href="javascript:alert(1)">click</a>""")]
        [InlineData("""<a href="file:///c:/x.exe">click</a>""")]
        [InlineData("""<a name="x">click</a>""")]
        public void Other_addresses_are_only_text(string html)
            => Assert.Equal([new TextPart("click")], RichText.FromHtml(html));

        [Fact]
        public void Picture_with_a_link_shows_the_address()
            => Assert.Equal([new TextPart("https://a.test/", "https://a.test/")], RichText.FromHtml("""<a href='https://a.test/'><img src="x.png"></a>"""));

        [Theory]
        [InlineData(null)]
        [InlineData("<p>&nbsp;</p>")]
        public void Empty_text_has_no_parts(string? html)
            => Assert.Empty(RichText.FromHtml(html));
    }
}
