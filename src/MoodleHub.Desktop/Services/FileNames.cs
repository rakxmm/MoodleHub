using System.IO;

namespace MoodleHub.Desktop.Services
{
    /// <summary>File and course names come from the server, so they must not choose the folder.</summary>
    public static class FileNames
    {
        private const string Fallback = "_";
        private const int MaxLength = 100;

        private static readonly string[] ReservedNames =
        [
            "CON", "PRN", "AUX", "NUL",
            .. Enumerable.Range(0, 10).Select(x => $"COM{x}"),
            .. Enumerable.Range(0, 10).Select(x => $"LPT{x}"),
        ];

        public static string MakeSafe(string name)
        {
            foreach (var character in Path.GetInvalidFileNameChars())
                name = name.Replace(character, '_');

            name = Shorten(name.Trim().TrimEnd('.', ' '));

            var firstPart = name.Split('.')[0].Trim().ToUpperInvariant();
            return name == "" || ReservedNames.Contains(firstPart) ? Fallback + name : name;
        }

        /// <summary>a.pdf, a (2).pdf, a (3).pdf, ...</summary>
        public static string WithNumber(string fileName, int number)
            => number == 1
                ? fileName
                : $"{Path.GetFileNameWithoutExtension(fileName)} ({number}){Path.GetExtension(fileName)}";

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
