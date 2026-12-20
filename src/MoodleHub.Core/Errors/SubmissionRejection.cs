namespace MoodleHub.Core.Errors
{
    /// <summary>Why files cannot be submitted.</summary>
    public enum SubmissionRejection
    {
        // Closed, locked, already final or it needs something else than files
        NotPossible,

        NoFiles,

        TooManyFiles,

        FileTooBig,

        WrongFileType,

        // The teacher wants a confirmation that it is the student's own work
        StatementNotAccepted,

        // Moodle accepted the submission, but some of the files are not in it
        FilesMissing,
    }
}
