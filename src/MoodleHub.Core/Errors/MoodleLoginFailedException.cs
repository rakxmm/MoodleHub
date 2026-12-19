namespace MoodleHub.Core.Errors
{
    /// <summary>login/token.php refused to issue a token.</summary>
    public class MoodleLoginFailedException : MoodleException
    {
        public MoodleLoginFailedException(string instance, string errorCode, string message)
            : base(instance, errorCode, message)
        {
        }
    }
}
