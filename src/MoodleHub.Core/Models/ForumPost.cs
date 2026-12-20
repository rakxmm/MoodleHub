namespace MoodleHub.Core.Models
{
    public record ForumPost
    {
        public long Id { get; init; }

        /// <summary>0 for the first post of the discussion.</summary>
        public long ParentId { get; init; }

        public string Subject { get; init; } = "";
        /// <summary>The subject Moodle suggests for a reply, "Re: ...".</summary>
        public string? ReplySubject { get; init; }

        public string? Message { get; init; }
        public ForumPostAuthor? Author { get; init; }
        public DateTimeOffset? TimeCreated { get; init; }
        public ForumPostCapabilities? Capabilities { get; init; }
        public IReadOnlyList<MoodleFileInfo> Attachments { get; init; } = [];
    }
}
