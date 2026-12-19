namespace MoodleHub.Core.Errors
{
    /// <summary>The token works, but the user may not see this, e.g. a course that hides its grades.</summary>
    public class MoodleAccessDeniedException : MoodleException
    {
        public MoodleAccessDeniedException(string instance, string errorCode, string message)
            : base(instance, errorCode, message)
        {
        }
    }
}
