namespace MoodleHub.Core.Errors
{
    /// <summary>The URL does not belong to the instance, so the token must not be sent there.</summary>
    public class MoodleFileUrlException : Exception
    {
        public MoodleFileUrlException(string message) : base(message)
        {
        }
    }
}
