namespace MoodleHub.Core.Errors
{
    public class UnknownMoodleInstanceException : Exception
    {
        public UnknownMoodleInstanceException(string instance)
            : base($"Moodle instance '{instance}' is not configured.")
        {
        }
    }
}
