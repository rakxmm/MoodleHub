namespace MoodleHub.Core.Hub
{
    /// <summary>Merged items of all instances that answered, plus one error for each one that did not.</summary>
    public record HubResult<T>(IReadOnlyList<T> Items, IReadOnlyList<HubError> Errors)
    {
        public static HubResult<T> Combine(IReadOnlyCollection<HubResult<T>> results)
            => new HubResult<T>(
                results.SelectMany(x => x.Items).ToList(),
                results.SelectMany(x => x.Errors).ToList());
    }
}
