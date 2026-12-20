using System.IO;
using MoodleHub.Core.Errors;
using MoodleHub.Core.Hub;
using MoodleHub.Desktop.Languages;

namespace MoodleHub.Desktop.Services
{
    /// <summary>A readable text for everything that can go wrong.</summary>
    public static class Messages
    {
        public static string For(Exception exception)
            => exception switch
            {
                MoodleLoginFailedException { ErrorCode: "invalidlogin" } => Strings.Current.WrongLogin,
                MoodleInvalidTokenException e => For(new HubError(e.Instance, e.ErrorCode, e.Message, LoginRequired: true)),
                MoodleException e => For(new HubError(e.Instance, e.ErrorCode, e.Message, LoginRequired: false)),
                InstanceRejectedException e => For(e),
                SubmissionRejectedException e => For(e),
                MoodleFileUrlException => Strings.Current.FileNotInMoodle,
                IOException or UnauthorizedAccessException => Strings.Current.FileProblem(exception.Message),
                _ => Strings.Current.UnknownError(exception.Message),
            };

        public static string For(HubError error)
        {
            if (error.Code == MoodleErrorCodes.NotLoggedIn)
                return Strings.Current.NotLoggedInTo(error.Instance);

            if (error.LoginRequired)
                return Strings.Current.LoginExpiredIn(error.Instance);

            return error.Code switch
            {
                MoodleErrorCodes.Unreachable => Strings.Current.Unreachable(error.Instance),
                MoodleErrorCodes.InsecureConnection => Strings.Current.InsecureConnection(error.Instance),
                MoodleErrorCodes.Redirect => Strings.Current.Redirected(error.Instance),
                MoodleErrorCodes.AssignmentMissing => Strings.Current.AssignmentMissing,
                MoodleErrorCodes.Timeout => Strings.Current.TimedOut(error.Instance),
                MoodleErrorCodes.HttpError or MoodleErrorCodes.InvalidResponse or MoodleErrorCodes.Unexpected
                    => Strings.Current.MoodleFailed(error.Instance),
                // Moodle's own messages are already in the user's language
                _ => Text.FromHtml(error.Message),
            };
        }

        private static string For(SubmissionRejectedException exception)
            => exception.Reason switch
            {
                SubmissionRejection.NotPossible => Strings.Current.SubmissionNotPossible,
                SubmissionRejection.TooManyFiles => Strings.Current.TooManyFiles(exception.Detail),
                SubmissionRejection.FileTooBig => Strings.Current.FileTooBig(exception.Detail),
                SubmissionRejection.WrongFileType => Strings.Current.WrongFileType(exception.Detail),
                SubmissionRejection.StatementNotAccepted => Strings.Current.StatementNotAccepted,
                SubmissionRejection.FilesMissing => Strings.Current.FilesMissing(exception.Detail),
                _ => exception.Message,
            };

        private static string For(InstanceRejectedException exception)
            => exception.Reason switch
            {
                InstanceRejection.InvalidAddress => Strings.Current.InvalidAddress,
                InstanceRejection.AlreadyAdded => Strings.Current.AlreadyAdded,
                InstanceRejection.NotMoodle => Strings.Current.NotMoodle,
                InstanceRejection.DifferentAddress => Strings.Current.DifferentAddress(exception.ActualAddress),
                InstanceRejection.BrowserLogin => Strings.Current.BrowserLogin,
                InstanceRejection.ServicesDisabled => Strings.Current.ServicesDisabled,
                InstanceRejection.Configured => Strings.Current.ConfiguredInFile,
                _ => exception.Message,
            };
    }
}
