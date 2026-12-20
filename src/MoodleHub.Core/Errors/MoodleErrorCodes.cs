namespace MoodleHub.Core.Errors
{
    /// <summary>Codes for problems that Moodle itself has no errorcode for.</summary>
    public static class MoodleErrorCodes
    {
        public const string NotLoggedIn = "notloggedin";
        public const string Unreachable = "unreachable";
        public const string InsecureConnection = "insecureconnection";
        public const string Timeout = "timeout";
        public const string Redirect = "redirect";
        public const string InvalidResponse = "invalidresponse";
        public const string HttpError = "httperror";
        public const string AssignmentMissing = "assignmentmissing";
        public const string Unexpected = "unexpected";
    }
}
