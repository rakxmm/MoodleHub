using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The last known items of all instances. Items of an instance that does not answer are kept.</summary>
    public class HubList<T> where T : IHubItem
    {
        public IReadOnlyList<T> Items { get; private set; } = [];

        public void Update(HubResult<T> result)
        {
            var failed = result.Errors.Where(x => x.CourseId == null).Select(x => x.Instance).ToHashSet();
            var kept = Items.Where(x => failed.Contains(x.Instance)).ToList();
            if (kept.Count == 0)
            {
                Items = result.Items;
                return;
            }

            // The instances stay in the same order as before
            var order = Items.Concat(result.Items).Select(x => x.Instance).Distinct().ToList();
            Items = kept.Concat(result.Items).OrderBy(x => order.IndexOf(x.Instance)).ToList();
        }

        public void Clear() => Items = [];
    }
}
