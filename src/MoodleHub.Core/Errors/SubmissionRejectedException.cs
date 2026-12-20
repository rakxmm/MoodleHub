namespace MoodleHub.Core.Errors
{
    /// <summary>The files do not fit the rules of the assignment.</summary>
    public class SubmissionRejectedException : Exception
    {
        public SubmissionRejectedException(SubmissionRejection reason, string detail = "")
            : base($"The submission was rejected: {reason}. {detail}".Trim())
        {
            Reason = reason;
            Detail = detail;
        }

        public SubmissionRejection Reason { get; }

        /// <summary>The limit or the files it is about.</summary>
        public string Detail { get; }
    }
}
