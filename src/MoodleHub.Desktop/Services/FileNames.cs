using System.IO;

namespace MoodleHub.Desktop.Services
{
    /// <summary>File names come from the server, so they must not choose the folder.</summary>
    public static class FileNames
    {
        private const string Fallback = "_";
        private const int MaxLength = 100;

        private static readonly string[] DocumentExtensions =
        [
            ".pdf", ".txt", ".md", ".csv", ".rtf",
            ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".ods", ".odp",
            ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".webp",
            ".mp3", ".wav", ".mp4", ".mkv", ".avi", ".zip",
        ];

        private static readonly string[] ReservedNames =
        [
            "CON", "PRN", "AUX", "NUL",
            .. Enumerable.Range(0, 10).Select(x => $"COM{x}"),
            .. Enumerable.Range(0, 10).Select(x => $"LPT{x}"),
        ];

        /// <summary>Not for programs, scripts, HTML and macro documents.</summary>
        public static bool IsDocument(string name)
            => DocumentExtensions.Contains(Path.GetExtension(name).ToLowerInvariant());

        public static string MakeSafe(string name)
        {
            foreach (var character in Path.GetInvalidFileNameChars())
                name = name.Replace(character, '_');

            name = Shorten(RemoveDoubleExtension(name.Trim().TrimEnd('.', ' ')));

            var firstPart = name.Split('.')[0].Trim().ToUpperInvariant();
            return name == "" || ReservedNames.Contains(firstPart) ? Fallback + name : name;
        }

        /// <summary>a.pdf, a (2).pdf, a (3).pdf, ...</summary>
        public static string WithNumber(string fileName, int number)
            => number == 1
                ? fileName
                : $"{Path.GetFileNameWithoutExtension(fileName)} ({number}){Path.GetExtension(fileName)}";

        // a.pdf.pdf and a.docx.pdf are both a.pdf
        private static string RemoveDoubleExtension(string name)
        {
            var withoutExtension = Path.GetFileNameWithoutExtension(name);
            if (!IsDocument(name) || !IsDocument(withoutExtension))
                return name;

            return RemoveDoubleExtension(Path.GetFileNameWithoutExtension(withoutExtension) + Path.GetExtension(name));
        }

        private static string Shorten(string name)
        {
            if (name.Length <= MaxLength)
                return name;

            var extension = Path.GetExtension(name);
            if (extension.Length > 10)
                extension = "";

            return name[..(MaxLength - extension.Length)].TrimEnd('.', ' ') + extension;
        }
    }
}
