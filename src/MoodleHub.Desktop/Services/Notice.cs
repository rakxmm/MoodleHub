using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;

namespace MoodleHub.Desktop.Services
{
    /// <summary>A problem shown above the page.</summary>
    public record Notice(string Text, bool LoginRequired)
    {
        public static Notice From(Exception exception)
            => new Notice(Messages.For(exception), exception is MoodleInvalidTokenException);

        /// <summary>Null when nothing went wrong.</summary>
        public static Notice? From(IEnumerable<HubError> errors)
            => Combine(errors.Select(x => new Notice(Messages.For(x), x.LoginRequired)).ToArray());

        public static Notice? Combine(params Notice?[] notices)
        {
            var problems = notices.OfType<Notice>().ToList();
            if (problems.Count == 0)
                return null;

            var lines = problems.SelectMany(x => x.Text.Split('\n')).Distinct();
            return new Notice(string.Join('\n', lines), problems.Any(x => x.LoginRequired));
        }
    }
}
