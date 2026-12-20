using System.Globalization;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    /// <summary>Finds modules and files by name, ignoring case and diacritics.</summary>
    internal static class MaterialFinder
    {
        public static IReadOnlyList<MaterialMatch> Find(
            string instance, Course course, IReadOnlyList<CourseSection> sections, string query)
        {
            var matches = new List<MaterialMatch>();

            foreach (var section in sections)
            {
                foreach (var module in section.Modules)
                {
                    var moduleName = HtmlText.Decode(module.Name);
                    var moduleMatches = Matches(moduleName, query);
                    var files = module.Contents.Where(x => moduleMatches || Matches(x.FileName ?? "", query)).ToList();

                    if (!moduleMatches && files.Count == 0)
                        continue;

                    matches.Add(new MaterialMatch(
                        instance,
                        course.Id,
                        HtmlText.Decode(course.FullName),
                        HtmlText.Decode(section.Name),
                        module.Id,
                        module.Instance,
                        moduleName,
                        module.ModName,
                        module.Url,
                        files));
                }
            }

            return matches;
        }

        private static bool Matches(string text, string query)
        {
            var compareInfo = CultureInfo.InvariantCulture.CompareInfo;
            return compareInfo.IndexOf(text, query, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        }
    }
}
