using System.Globalization;

namespace MoodleHub.Desktop.Languages
{
    /// <summary>
    /// Every text of the app. A language is a class that overrides all of them, so a missing
    /// translation does not compile.
    /// </summary>
    public abstract class Strings
    {
        public static Strings Current => Translator.Instance.Strings;

        public abstract CultureInfo Culture { get; }

        public abstract string DateAndTimeFormat { get; }

        // Pages
        public abstract string Overview { get; }
        public abstract string Deadlines { get; }
        public abstract string Grades { get; }
        public abstract string Settings { get; }
        public abstract string Courses { get; }
        public abstract string Contents { get; }
        public abstract string Assignments { get; }

        // Window
        public abstract string SearchMaterials { get; }
        public abstract string Search { get; }
        public abstract string Refresh { get; }
        public abstract string Loading { get; }
        public abstract string UseLightMode { get; }
        public abstract string UseDarkMode { get; }
        public abstract string InvalidSettings { get; }

        // Deadlines
        public abstract string NextDeadlines { get; }
        public abstract string NoDeadlinesSoon { get; }
        public abstract string NoDeadlines { get; }
        public abstract string InWeek { get; }
        public abstract string InMonth { get; }
        public abstract string Later { get; }
        public abstract string Overdue { get; }
        public abstract string Tomorrow { get; }
        public abstract string InMinutes(int count);
        public abstract string InHours(int count);
        public abstract string InDays(int count);

        // Search
        public abstract string SearchTitle(string query);
        public abstract string Searching { get; }
        public abstract string NothingFound { get; }
        public abstract string Results(int count);

        // Course
        public abstract string CoursePart { get; }
        public abstract string OpenInMoodle { get; }
        public abstract string Downloading { get; }
        public abstract string NoContents { get; }
        public abstract string NoAssignments { get; }
        public abstract string Link { get; }
        public abstract string Assignment { get; }
        public abstract string Quiz { get; }
        public abstract string Forum { get; }
        public abstract string Page { get; }
        public abstract string Book { get; }
        public abstract string Survey { get; }
        public abstract string Glossary { get; }
        public abstract string Activity { get; }

        // Assignments
        public abstract string NoDueDate { get; }
        public abstract string Due(string time);
        public abstract string StatusUnknown { get; }
        public abstract string NoSubmission { get; }
        public abstract string Submitted { get; }
        public abstract string Draft { get; }
        public abstract string Reopened { get; }
        public abstract string NotSubmitted { get; }
        public abstract string Description { get; }
        public abstract string Attachments { get; }
        public abstract string SubmittedFiles { get; }
        public abstract string SubmitFiles { get; }
        public abstract string ChangeFiles { get; }
        public abstract string ChooseOthers { get; }
        public abstract string Cancel { get; }
        public abstract string Submit { get; }
        public abstract string Submitting { get; }
        public abstract string ReplacesFiles(string names);
        public abstract string SubmissionIsFinal { get; }
        public abstract string SubmissionForGroup { get; }
        public abstract string SubmissionIsLate { get; }
        public abstract string SubmissionStatement(string text);

        // Forums
        public abstract string NoDiscussions { get; }
        public abstract string Replies(int count);
        public abstract string Reply { get; }
        public abstract string Send { get; }
        public abstract string Sending { get; }
        public abstract string YourReply { get; }
        public abstract string ReplyIsPublic { get; }

        // Grades
        public abstract string NoGrades { get; }
        public abstract string NoCourseGrades { get; }
        public abstract string GradesHidden { get; }
        public abstract string CourseTotal { get; }
        public abstract string CategoryTotal { get; }
        public abstract string UnknownCourse(long id);

        // Settings
        public abstract string Appearance { get; }
        public abstract string ColorMode { get; }
        public abstract string Automatic { get; }
        public abstract string Light { get; }
        public abstract string Dark { get; }
        public abstract string Language { get; }
        public abstract string Accounts { get; }
        public abstract string LogIn { get; }
        public abstract string LogOut { get; }
        public abstract string Remove { get; }
        public abstract string Username { get; }
        public abstract string Password { get; }
        public abstract string PasswordNotStored { get; }
        public abstract string LoggedInAs(string? name);
        public abstract string LoggedOut { get; }
        public abstract string LoginExpired { get; }
        public abstract string MoodleUnavailable { get; }
        public abstract string AddMoodle { get; }
        public abstract string Add { get; }
        public abstract string Address { get; }
        public abstract string AddressHint { get; }
        public abstract string AddressExample { get; }
        public abstract string Updates { get; }
        public abstract string On { get; }
        public abstract string Off { get; }
        public abstract string UpdatesExplained { get; }
        public abstract string Version(string version);
        public abstract string UpdateReady(string version);

        // Errors
        public abstract string FillInLogin { get; }
        public abstract string WrongLogin { get; }
        public abstract string FileNotInMoodle { get; }
        public abstract string FileProblem(string reason);
        public abstract string UnknownError(string reason);
        public abstract string NotLoggedInTo(string instance);
        public abstract string LoginExpiredIn(string instance);
        public abstract string Unreachable(string instance);
        public abstract string InsecureConnection(string instance);
        public abstract string Redirected(string instance);
        public abstract string TimedOut(string instance);
        public abstract string MoodleFailed(string instance);
        public abstract string InvalidAddress { get; }
        public abstract string AlreadyAdded { get; }
        public abstract string NotMoodle { get; }
        public abstract string DifferentAddress(string? address);
        public abstract string BrowserLogin { get; }
        public abstract string ServicesDisabled { get; }
        public abstract string ConfiguredInFile { get; }
        public abstract string SubmissionNotPossible { get; }
        public abstract string TooManyFiles(string limit);
        public abstract string FileTooBig(string name);
        public abstract string WrongFileType(string types);
        public abstract string StatementNotAccepted { get; }
        public abstract string FilesMissing(string names);
        public abstract string AssignmentMissing { get; }
    }
}
