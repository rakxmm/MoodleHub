namespace MoodleHub.Core.Hub
{
    /// <summary>Anything that comes from one of the instances.</summary>
    public interface IHubItem
    {
        string Instance { get; }
    }
}
