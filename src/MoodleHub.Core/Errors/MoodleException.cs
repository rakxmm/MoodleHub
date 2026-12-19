namespace MoodleHub.Core.Errors
{
    /// <summary>An instance answered with an error, gave an unusable answer, or could not be reached.</summary>
    public class MoodleException : Exception
    {
        public MoodleException(string instance, string errorCode, string message, Exception? inner = null)
            : base(message, inner)
        {
            Instance = instance;
            ErrorCode = errorCode;
        }

        public string Instance { get; }

        /// <summary>Moodle's own errorcode, or one of <see cref="MoodleErrorCodes"/>.</summary>
        public string ErrorCode { get; }
    }
}
