using CommunityToolkit.Mvvm.Input;
using MoodleHub.Core.Hub;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Languages;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>The discussions of a forum, also of the announcements of a course.</summary>
    public class ForumViewModel : ListActivityViewModel<ForumDiscussion, DiscussionRow>
    {
        private readonly MoodleHubService _hub;
        private readonly INavigator _navigator;

        public ForumViewModel(MoodleHubService hub, ActivityLink link, INavigator navigator) : base(link, navigator)
        {
            _hub = hub;
            _navigator = navigator;
        }

        public override string EmptyText => Strings.Current.NoDiscussions;

        protected override async Task<IReadOnlyList<ForumDiscussion>> GetDataAsync(CancellationToken ct)
            => await _hub.GetDiscussionsAsync(Course.Instance, Link.Id, ct);

        protected override IReadOnlyList<DiscussionRow> ToRows(IReadOnlyList<ForumDiscussion> data)
            => data.Select(ToRow).ToList();

        private DiscussionRow ToRow(ForumDiscussion discussion)
        {
            var name = Text.FromHtml(discussion.Name);
            var created = discussion.Created ?? discussion.TimeModified;

            return new DiscussionRow(
                name,
                Text.Join(discussion.UserFullName, created == null ? "" : Text.DateAndTime(created.Value)),
                discussion.NumReplies == 0 ? "" : Strings.Current.Replies(discussion.NumReplies),
                discussion.Pinned,
                new RelayCommand(() => Open(discussion.Id, name)));
        }

        private void Open(long id, string name)
            => _navigator.OpenActivity(new ActivityLink(
                Course, ActivityTypes.Discussion, id, name, Course.GetUrl($"mod/forum/discuss.php?d={id}")) { Parent = Link });
    }
}
