using MoodleHub.Core.Configuration;

namespace MoodleHub.Core.Tests
{
    internal class FakeInstanceStore : IInstanceStore
    {
        public IReadOnlyList<MoodleInstance> Instances { get; private set; } = [];

        public IReadOnlyList<MoodleInstance> Load() => Instances;

        public void Save(IReadOnlyList<MoodleInstance> instances) => Instances = instances;
    }
}
