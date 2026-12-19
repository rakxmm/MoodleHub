using MoodleHub.Core.Configuration;
using MoodleHub.Core.Http;

namespace MoodleHub.Core.Tests
{
    internal static class TestData
    {
        public static MoodleInstance Uniza => new() { Name = "uniza", BaseUrl = "https://moodle.example.test" };

        public static MoodleClient Client(FakeHandler handler) => new(Uniza, handler, new FakeTokenStore("uniza"), 4);
    }
}
