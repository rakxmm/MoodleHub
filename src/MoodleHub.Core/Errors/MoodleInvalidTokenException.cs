namespace MoodleHub.Core.Errors
{
    /// <summary>There is no usable token: the user has to log in (again).</summary>
    public class MoodleInvalidTokenException : MoodleException
    {
        public MoodleInvalidTokenException(string instance, string errorCode, string message)
            : base(instance, errorCode, message)
        {
        }
    }
}
