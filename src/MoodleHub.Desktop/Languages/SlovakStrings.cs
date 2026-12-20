using System.Globalization;

namespace MoodleHub.Desktop.Languages
{
    public class SlovakStrings : Strings
    {
        public override CultureInfo Culture { get; } = CultureInfo.GetCultureInfo("sk-SK");

        public override string DateAndTimeFormat => "dddd d. MMMM, H:mm";

        // Pages
        public override string Overview => "Prehľad";
        public override string Deadlines => "Termíny";
        public override string Grades => "Známky";
        public override string Settings => "Nastavenia";
        public override string Courses => "Kurzy";
        public override string Contents => "Obsah";
        public override string Assignments => "Zadania";

        // Window
        public override string SearchMaterials => "Hľadať materiály";
        public override string Search => "Hľadať";
        public override string Refresh => "Obnoviť";
        public override string Loading => "Načítavam";
        public override string UseLightMode => "Prepnúť na svetlý režim";
        public override string UseDarkMode => "Prepnúť na tmavý režim";
        public override string InvalidSettings => "Nastavenia v appsettings.json nie sú v poriadku:";

        // Deadlines
        public override string NextDeadlines => "Najbližšie termíny";
        public override string NoDeadlinesSoon => "Najbližších 30 dní nemáš žiadny termín.";
        public override string NoDeadlines => "Nemáš žiadne termíny. Užívaj si to.";
        public override string InWeek => "Najbližších 7 dní";
        public override string InMonth => "Do mesiaca";
        public override string Later => "Neskôr";
        public override string Overdue => "po termíne";
        public override string Tomorrow => "zajtra";
        public override string InMinutes(int count) => "o " + Count(count, "minútu", "minúty", "minút");
        public override string InHours(int count) => "o " + Count(count, "hodinu", "hodiny", "hodín");
        public override string InDays(int count) => "o " + Count(count, "deň", "dni", "dní");

        // Search
        public override string SearchTitle(string query) => $"„{query}“";
        public override string Searching => "Prehľadávam všetky kurzy…";
        public override string NothingFound => "V názvoch materiálov a súborov som nič nenašiel.";
        public override string Results(int count) => Count(count, "výsledok", "výsledky", "výsledkov");

        // Course
        public override string CoursePart => "Časť kurzu";
        public override string OpenInMoodle => "Otvoriť v Moodli";
        public override string Downloading => "Sťahujem…";
        public override string NoContents => "V tomto kurze zatiaľ nič nie je.";
        public override string NoAssignments => "Tento kurz nemá žiadne zadania.";
        public override string Link => "Odkaz";
        public override string Assignment => "Zadanie";
        public override string Quiz => "Test";
        public override string Forum => "Fórum";
        public override string Page => "Stránka";
        public override string Book => "Kniha";
        public override string Survey => "Anketa";
        public override string Glossary => "Slovník";
        public override string Activity => "Aktivita";

        // Assignments
        public override string NoDueDate => "Bez termínu";
        public override string Due(string time) => $"Termín: {time}";
        public override string StatusUnknown => "Stav neznámy";
        public override string NoSubmission => "Bez odovzdania";
        public override string Submitted => "Odovzdané";
        public override string Draft => "Rozpísané";
        public override string Reopened => "Znovu otvorené";
        public override string NotSubmitted => "Neodovzdané";
        public override string Description => "Popis";
        public override string Attachments => "Prílohy";
        public override string SubmittedFiles => "Odovzdané súbory";
        public override string SubmitFiles => "Odovzdať súbory";
        public override string ChangeFiles => "Zmeniť súbory";
        public override string ChooseOthers => "Vybrať iné";
        public override string Cancel => "Zrušiť";
        public override string Submit => "Odovzdať";
        public override string Submitting => "Odovzdávam…";
        public override string ReplacesFiles(string names) => $"Nahradia sa doteraz odovzdané súbory: {names}";
        public override string SubmissionIsFinal => "Odovzdanie je konečné, súbory už potom nezmeníš.";
        public override string SubmissionForGroup => "Odovzdávaš za celú skupinu.";
        public override string SubmissionIsLate => "Termín už uplynul, odovzdanie bude oneskorené.";
        public override string SubmissionStatement(string text) => $"Odovzdaním potvrdzuješ: {text}";

        // Forums
        public override string NoDiscussions => "V tomto fóre zatiaľ nikto nič nenapísal.";
        public override string Replies(int count) => Count(count, "odpoveď", "odpovede", "odpovedí");
        public override string Reply => "Odpovedať";
        public override string Send => "Odoslať";
        public override string Sending => "Odosielam…";
        public override string YourReply => "Tvoja odpoveď";
        public override string ReplyIsPublic => "Odpoveď uvidí každý, kto má prístup do tohto fóra.";

        // Grades
        public override string NoGrades => "Zatiaľ tu nie sú žiadne známky.";
        public override string NoCourseGrades => "V tomto kurze zatiaľ nie sú žiadne známky.";
        public override string GradesHidden => "Učiteľ v tomto kurze známky nezobrazuje.";
        public override string CourseTotal => "Spolu za kurz";
        public override string CategoryTotal => "Spolu za kategóriu";
        public override string UnknownCourse(long id) => $"Kurz {id}";

        // Settings
        public override string Appearance => "Vzhľad";
        public override string ColorMode => "Farebný režim";
        public override string Automatic => "Automaticky";
        public override string Light => "Svetlý";
        public override string Dark => "Tmavý";
        public override string Language => "Jazyk";
        public override string Accounts => "Účty";
        public override string LogIn => "Prihlásiť sa";
        public override string LogOut => "Odhlásiť";
        public override string Remove => "Odstrániť";
        public override string Username => "Prihlasovacie meno";
        public override string Password => "Heslo";
        public override string PasswordNotStored => "Heslo sa neukladá, použije sa len na získanie prístupu.";
        public override string LoggedInAs(string? name) => $"Prihlásený ako {name}";
        public override string LoggedOut => "Neprihlásený";
        public override string LoginExpired => "Prihlásenie vypršalo, prihlás sa znova";
        public override string MoodleUnavailable => "Moodle je teraz nedostupný";
        public override string AddMoodle => "Pridať ďalší Moodle";
        public override string Add => "Pridať";
        public override string Address => "Adresa Moodle";
        public override string AddressHint => "Adresa skopírovaná z prehliadača";
        public override string AddressExample => "napríklad fridle.kst.fri.uniza.sk";
        public override string Updates => "Aktualizácie";
        public override string On => "Zapnuté";
        public override string Off => "Vypnuté";
        public override string UpdatesExplained => "Pri štarte sa appka pozrie na GitHub, novú verziu stiahne a nainštaluje pri ďalšom spustení.";
        public override string Version(string version) => $"Verzia {version}";
        public override string UpdateReady(string version) => $"Verzia {version} je stiahnutá, nainštaluje sa pri ďalšom spustení.";

        // Errors
        public override string FillInLogin => "Vyplň meno aj heslo.";
        public override string WrongLogin => "Nesprávne meno alebo heslo.";
        public override string FileNotInMoodle => "Tento súbor nie je uložený v Moodle, preto ho neviem stiahnuť.";
        public override string FileProblem(string reason) => $"Problém so súborom: {reason}";
        public override string UnknownError(string reason) => $"Niečo sa pokazilo: {reason}";
        public override string NotLoggedInTo(string instance) => $"Do Moodle „{instance}“ nie si prihlásený.";
        public override string LoginExpiredIn(string instance) => $"Prihlásenie do „{instance}“ vypršalo. Prihlás sa znova.";
        public override string Unreachable(string instance) => $"Moodle „{instance}“ je nedostupný. Skontroluj pripojenie.";
        public override string InsecureConnection(string instance) => $"Moodle „{instance}“ nemá platný certifikát, preto sa k nemu nepripojím.";
        public override string Redirected(string instance) => $"Moodle „{instance}“ presmeroval na inú adresu. Skopíruj ju z prehliadača.";
        public override string TimedOut(string instance) => $"Moodle „{instance}“ neodpovedal včas.";
        public override string MoodleFailed(string instance) => $"Moodle „{instance}“ vrátil chybu.";
        public override string InvalidAddress => "Toto nie je adresa webu. Skopíruj ju z prehliadača, napríklad https://moodle.uniza.sk.";
        public override string AlreadyAdded => "Tento Moodle už v zozname máš.";
        public override string NotMoodle => "Na tejto adrese som nenašiel Moodle, ku ktorému sa dá pripojiť.";
        public override string DifferentAddress(string? address) => $"Tento Moodle má správnu adresu {address}. Ak jej veríš, zadaj ju.";
        public override string BrowserLogin => "Tento Moodle používa prihlásenie cez prehliadač (SSO), to zatiaľ neviem.";
        public override string ServicesDisabled => "Tento Moodle má vypnutý prístup pre mobilnú aplikáciu. Zapnúť ho môže len jeho správca.";
        public override string ConfiguredInFile => "Tento Moodle je v súbore appsettings.json, odstrániť sa dá len tam.";
        public override string SubmissionNotPossible => "Do tohto zadania sa teraz z appky odovzdať nedá. Otvor ho v Moodli.";
        public override string TooManyFiles(string limit) => $"Súborov je priveľa, zadanie ich dovoľuje najviac {limit}.";
        public override string FileTooBig(string name) => $"Súbor {name} je väčší, ako zadanie dovoľuje.";
        public override string WrongFileType(string types) => $"Zadanie prijíma len tieto typy súborov: {types}";
        public override string StatementNotAccepted => "Učiteľ medzitým zadanie zmenil. Obnov stránku a skús to znova.";
        public override string FilesMissing(string names) => $"Moodle neuložil tieto súbory: {names}. Skontroluj zadanie v Moodli.";
        public override string AssignmentMissing => "Toto zadanie v Moodli už nie je alebo je skryté.";

        // 1 deň, 2 dni, 5 dní
        private static string Count(int count, string one, string few, string many)
        {
            if (count == 1)
                return $"{count} {one}";

            return count >= 2 && count <= 4 ? $"{count} {few}" : $"{count} {many}";
        }
    }
}
