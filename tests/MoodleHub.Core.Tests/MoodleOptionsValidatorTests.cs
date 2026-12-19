using MoodleHub.Core.Configuration;

namespace MoodleHub.Core.Tests
{
    public class MoodleOptionsValidatorTests
    {
        private static bool IsValid(params (string Name, string Url)[] instances)
            => new MoodleOptionsValidator().Validate(null, new MoodleOptions
            {
                Instances = instances.Select(i => new MoodleInstance { Name = i.Name, BaseUrl = i.Url }).ToList(),
            }).Succeeded;

        [Theory]
        [InlineData("uniza", "https://moodle.example.test", true)]
        [InlineData("local", "http://localhost:8080/moodle", true)]
        [InlineData("uniza", "http://moodle.example.test", false)]
        [InlineData("uniza", "moodle.example.test", false)]
        [InlineData("uniza", "https://user:pass@moodle.example.test", false)]
        [InlineData("a/b", "https://moodle.example.test", false)]
        [InlineData("", "https://moodle.example.test", false)]
        public void Validates_name_and_url(string name, string url, bool valid) => Assert.Equal(valid, IsValid((name, url)));

        [Fact]
        public void Names_must_be_unique() => Assert.False(IsValid(("uniza", "https://a.test"), ("UNIZA", "https://b.test")));
    }
}
