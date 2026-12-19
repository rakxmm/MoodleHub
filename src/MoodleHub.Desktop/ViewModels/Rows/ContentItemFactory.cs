using System.IO;
using MoodleHub.Core.Models;
using MoodleHub.Desktop.Services;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Turns Moodle modules into lines on the screen.</summary>
    public class ContentItemFactory
    {
        private const string DocumentGlyph = "\uE8A5";
        private const string PageGlyph = "\uE7C3";

        private readonly FileOpener _fileOpener;

        public ContentItemFactory(FileOpener fileOpener)
        {
            _fileOpener = fileOpener;
        }

        public IReadOnlyList<ContentItem> Create(string instance, string courseName, CourseModule module)
            => module.ModName switch
            {
                "label" => CreateText(module),
                "resource" or "folder" => CreateFiles(instance, courseName, module),
                // Its modules come as a section of their own
                "subsection" => [],
                _ => [CreateLink(module)],
            };

        private static IReadOnlyList<ContentItem> CreateText(CourseModule module)
        {
            var text = Text.FromHtml(module.Description);
            if (text == "")
                text = Text.FromHtml(module.Name);

            return text == "" ? [] : [new ContentItem(text)];
        }

        private IReadOnlyList<ContentItem> CreateFiles(string instance, string courseName, CourseModule module)
        {
            var moduleName = Text.FromHtml(module.Name);
            var files = module.Contents.Where(x => x.Type == "file" && x.FileUrl != null).ToList();
            var isSingle = files.Count == 1;

            return files.Select(file =>
            {
                var fileName = file.FileName ?? moduleName;
                var type = Path.GetExtension(fileName).TrimStart('.').ToUpperInvariant();
                return new ContentItem(
                    isSingle ? moduleName : fileName,
                    Text.Join(isSingle ? "" : moduleName, type, Text.FileSize(file.FileSize)),
                    GetFileGlyph(type),
                    () => _fileOpener.OpenAsync(instance, courseName, file));
            }).ToList();
        }

        private static ContentItem CreateLink(CourseModule module)
        {
            var name = Text.FromHtml(module.Name);
            var externalUrl = module.Contents.FirstOrDefault(x => x.Type == "url")?.FileUrl;
            var url = externalUrl ?? module.Url;
            if (url == null)
                return new ContentItem(name);

            var (kind, glyph) = GetKind(module.ModName);
            return new ContentItem(name, kind, glyph, () =>
            {
                Browser.Open(url);
                return Task.CompletedTask;
            });
        }

        private static string GetFileGlyph(string type)
            => type switch
            {
                "PNG" or "JPG" or "JPEG" or "GIF" or "BMP" or "WEBP" or "SVG" => "\uE8B9",
                "MP4" or "MKV" or "AVI" or "MOV" => "\uE714",
                "MP3" or "WAV" => "\uE8D6",
                "ZIP" or "RAR" or "7Z" => "\uF012",
                _ => DocumentGlyph,
            };

        private static (string Kind, string Glyph) GetKind(string modName)
            => modName switch
            {
                "url" => ("Odkaz", "\uE71B"),
                "assign" => ("Zadanie", "\uE70F"),
                "quiz" => ("Test", "\uE9D5"),
                "forum" => ("Fórum", "\uE8F2"),
                "page" => ("Stránka", PageGlyph),
                "book" => ("Kniha", "\uE82D"),
                "choice" or "feedback" => ("Anketa", "\uE9D5"),
                "glossary" or "wiki" => ("Slovník", "\uE82D"),
                _ => ("Aktivita", PageGlyph),
            };
    }
}
