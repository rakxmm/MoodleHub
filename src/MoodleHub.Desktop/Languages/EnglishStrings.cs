using System.Globalization;

namespace MoodleHub.Desktop.Languages
{
    public class EnglishStrings : Strings
    {
        public override CultureInfo Culture { get; } = CultureInfo.GetCultureInfo("en-GB");

        public override string DateAndTimeFormat => "dddd d MMMM, H:mm";

        // Pages
        public override string Overview => "Overview";
        public override string Deadlines => "Deadlines";
        public override string Grades => "Grades";
        public override string Settings => "Settings";
        public override string Courses => "Courses";
        public override string Contents => "Contents";
        public override string Assignments => "Assignments";

        // Window
        public override string SearchMaterials => "Search materials";
        public override string Search => "Search";
        public override string Refresh => "Refresh";
        public override string Loading => "Loading";
        public override string UseLightMode => "Switch to light mode";
        public override string UseDarkMode => "Switch to dark mode";
        public override string InvalidSettings => "The settings in appsettings.json are not valid:";

        // Deadlines
        public override string NextDeadlines => "Next deadlines";
        public override string NoDeadlinesSoon => "You have no deadlines in the next 30 days.";
        public override string NoDeadlines => "You have no deadlines. Enjoy it.";
        public override string InWeek => "Next 7 days";
        public override string InMonth => "Within a month";
        public override string Later => "Later";
        public override string Overdue => "overdue";
        public override string Tomorrow => "tomorrow";
        public override string InMinutes(int count) => "in " + Count(count, "minute");
        public override string InHours(int count) => "in " + Count(count, "hour");
        public override string InDays(int count) => "in " + Count(count, "day");

        // Search
        public override string SearchTitle(string query) => $"“{query}”";
        public override string Searching => "Searching all courses…";
        public override string NothingFound => "No material or file has this in its name.";
        public override string Results(int count) => Count(count, "result");

        // Course
        public override string CoursePart => "Part of the course";
        public override string OpenInMoodle => "Open in Moodle";
        public override string Downloading => "Downloading…";
        public override string NoContents => "There is nothing in this course yet.";
        public override string NoAssignments => "This course has no assignments.";
        public override string Link => "Link";
        public override string Assignment => "Assignment";
        public override string Quiz => "Quiz";
        public override string Forum => "Forum";
        public override string Page => "Page";
        public override string Book => "Book";
        public override string Survey => "Survey";
        public override string Glossary => "Glossary";
        public override string Activity => "Activity";

        // Assignments
        public override string NoDueDate => "No deadline";
        public override string Due(string time) => $"Due: {time}";
        public override string StatusUnknown => "Status unknown";
        public override string NoSubmission => "Nothing to submit";
        public override string Submitted => "Submitted";
        public override string Draft => "Draft";
        public override string Reopened => "Reopened";
        public override string NotSubmitted => "Not submitted";
        public override string Description => "Description";
        public override string Attachments => "Attachments";
        public override string SubmittedFiles => "Submitted files";
        public override string SubmitFiles => "Submit files";
        public override string ChangeFiles => "Change files";
        public override string ChooseOthers => "Choose others";
        public override string Cancel => "Cancel";
        public override string Submit => "Submit";
        public override string Submitting => "Submitting…";
        public override string ReplacesFiles(string names) => $"This replaces the files submitted before: {names}";
        public override string SubmissionIsFinal => "This is final, you cannot change the files afterwards.";
        public override string SubmissionForGroup => "You are submitting for your whole group.";
        public override string SubmissionIsLate => "The deadline has passed, the submission will be late.";
        public override string SubmissionStatement(string text) => $"By submitting you confirm: {text}";

        // Forums
        public override string NoDiscussions => "Nobody has written anything in this forum yet.";
        public override string Replies(int count) => count == 1 ? "1 reply" : $"{count} replies";
        public override string Reply => "Reply";
        public override string Send => "Send";
        public override string Sending => "Sending…";
        public override string YourReply => "Your reply";
        public override string ReplyIsPublic => "Everybody with access to this forum will see the reply.";

        // Grades
        public override string NoGrades => "There are no grades yet.";
        public override string NoCourseGrades => "There are no grades in this course yet.";
        public override string GradesHidden => "The teacher does not show grades in this course.";
        public override string CourseTotal => "Course total";
        public override string CategoryTotal => "Category total";
        public override string UnknownCourse(long id) => $"Course {id}";

        // Settings
        public override string Appearance => "Appearance";
        public override string ColorMode => "Colour mode";
        public override string Automatic => "Automatic";
        public override string Light => "Light";
        public override string Dark => "Dark";
        public override string Language => "Language";
        public override string Accounts => "Accounts";
        public override string LogIn => "Log in";
        public override string LogOut => "Log out";
        public override string Remove => "Remove";
        public override string Username => "Username";
        public override string Password => "Password";
        public override string PasswordNotStored => "The password is not stored, it is only used to get access.";
        public override string LoggedInAs(string? name) => $"Logged in as {name}";
        public override string LoggedOut => "Not logged in";
        public override string LoginExpired => "The login has expired, log in again";
        public override string MoodleUnavailable => "Moodle is not available now";
        public override string AddMoodle => "Add another Moodle";
        public override string Add => "Add";
        public override string Address => "Moodle address";
        public override string AddressHint => "Address copied from the browser";
        public override string AddressExample => "for example fridle.kst.fri.uniza.sk";
        public override string Updates => "Updates";
        public override string On => "On";
        public override string Off => "Off";
        public override string UpdatesExplained => "The app looks at GitHub when it starts, downloads a new version and installs it at the next start.";
        public override string Version(string version) => $"Version {version}";
        public override string UpdateReady(string version) => $"Version {version} is downloaded and will be installed at the next start.";

        // Errors
        public override string FillInLogin => "Fill in both the username and the password.";
        public override string WrongLogin => "Wrong username or password.";
        public override string FileNotInMoodle => "This file is not stored in Moodle, so it cannot be downloaded.";
        public override string FileProblem(string reason) => $"Problem with the file: {reason}";
        public override string UnknownError(string reason) => $"Something went wrong: {reason}";
        public override string NotLoggedInTo(string instance) => $"You are not logged in to “{instance}”.";
        public override string LoginExpiredIn(string instance) => $"The login to “{instance}” has expired. Log in again.";
        public override string Unreachable(string instance) => $"Moodle “{instance}” is not available. Check your connection.";
        public override string InsecureConnection(string instance) => $"Moodle “{instance}” has no valid certificate, so the app does not connect to it.";
        public override string Redirected(string instance) => $"Moodle “{instance}” redirected to another address. Copy it from the browser.";
        public override string TimedOut(string instance) => $"Moodle “{instance}” did not answer in time.";
        public override string MoodleFailed(string instance) => $"Moodle “{instance}” returned an error.";
        public override string InvalidAddress => "This is not a web address. Copy it from the browser, for example https://moodle.uniza.sk.";
        public override string AlreadyAdded => "This Moodle is already in the list.";
        public override string NotMoodle => "There is no Moodle to connect to on this address.";
        public override string DifferentAddress(string? address) => $"The right address of this Moodle is {address}. If you trust it, enter it.";
        public override string BrowserLogin => "This Moodle uses a browser login (SSO), which is not supported yet.";
        public override string ServicesDisabled => "This Moodle has access for the mobile app turned off. Only its administrator can turn it on.";
        public override string ConfiguredInFile => "This Moodle is in the appsettings.json file and can only be removed there.";
        public override string SubmissionNotPossible => "Files cannot be submitted to this assignment from the app now. Open it in Moodle.";
        public override string TooManyFiles(string limit) => $"Too many files, the assignment allows at most {limit}.";
        public override string FileTooBig(string name) => $"The file {name} is bigger than the assignment allows.";
        public override string WrongFileType(string types) => $"The assignment accepts only these file types: {types}";
        public override string StatementNotAccepted => "The teacher has changed the assignment meanwhile. Refresh the page and try again.";
        public override string FilesMissing(string names) => $"Moodle did not save these files: {names}. Check the assignment in Moodle.";
        public override string AssignmentMissing => "This assignment is no longer in Moodle or it is hidden.";

        private static string Count(int count, string one)
            => count == 1 ? $"{count} {one}" : $"{count} {one}s";
    }
}
