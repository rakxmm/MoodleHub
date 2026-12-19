namespace MoodleHub.Core.Configuration
{
    /// <summary>Remembers the instances a user added, on top of those in the configuration.</summary>
    public interface IInstanceStore
    {
        IReadOnlyList<MoodleInstance> Load();

        void Save(IReadOnlyList<MoodleInstance> instances);
    }
}
