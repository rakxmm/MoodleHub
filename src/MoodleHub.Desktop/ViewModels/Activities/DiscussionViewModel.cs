using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The posts of one discussion, every reply under the post it belongs to.</summary>
    public class DiscussionViewModel : ListActivityViewModel<ForumPost, PostRow>
    {
        private const int IndentStep = 28;
        private const int MaxIndentSteps = 4;

        private readonly MoodleHubService _hub;
        private readonly ContentItemFactory _itemFactory;

        // Kept when the posts change, somebody else's post must not delete what the user is writing
        private readonly Dictionary<long, ReplyViewModel> _replies = [];

        public DiscussionViewModel(MoodleHubService hub, ContentItemFactory itemFactory, ActivityLink link, INavigator navigator)
            : base(link, navigator)
        {
            _hub = hub;
            _itemFactory = itemFactory;
        }

        public override string EmptyText => Strings.Current.NoDiscussions;

        protected override async Task<IReadOnlyList<ForumPost>> GetDataAsync(CancellationToken ct)
            => await _hub.GetPostsAsync(Course.Instance, Link.Id, ct);

        protected override IReadOnlyList<PostRow> ToRows(IReadOnlyList<ForumPost> data)
        {
            var ids = data.Select(x => x.Id).ToHashSet();
            var replies = data.ToLookup(x => x.ParentId);

            // A reply to a post that is not visible would get lost, so it starts its own branch
            var roots = data.Where(x => !ids.Contains(x.ParentId));
            return roots.SelectMany(x => ToBranch(x, replies, 0)).ToList();
        }

        private IEnumerable<PostRow> ToBranch(ForumPost post, ILookup<long, ForumPost> replies, int level)
            => replies[post.Id].SelectMany(x => ToBranch(x, replies, level + 1)).Prepend(ToRow(post, level));

        private PostRow ToRow(ForumPost post, int level)
            => new PostRow(
                post.Author?.FullName ?? "",
                post.TimeCreated == null ? "" : Text.DateAndTime(post.TimeCreated.Value),
                RichText.FromHtml(post.Message),
                _itemFactory.CreateFiles(Course.Instance, post.Attachments),
                Math.Min(level, MaxIndentSteps) * IndentStep,
                post.Capabilities?.Reply == true ? GetReply(post) : null);

        private ReplyViewModel GetReply(ForumPost post)
        {
            if (!_replies.TryGetValue(post.Id, out var reply))
            {
                var subject = post.ReplySubject ?? $"Re: {post.Subject}";
                reply = new ReplyViewModel(
                    message => _hub.ReplyAsync(Course.Instance, post.Id, subject, message),
                    () => LoadAsync(refresh: true));
                _replies[post.Id] = reply;
            }
            return reply;
        }
    }
}
