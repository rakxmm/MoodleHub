using System.Text;

namespace MoodleHub.Core.Http
{
    /// <summary>
    /// A form with fields and one file. MultipartFormDataContent cannot be used: it encodes names
    /// with diacritics in a way PHP does not understand.
    /// </summary>
    public class UploadContent : MultipartContent
    {
        public UploadContent(IReadOnlyDictionary<string, object?> fields, string fileName, Stream file) : base("form-data")
        {
            HeaderEncodingSelector = (_, _) => Encoding.UTF8;

            foreach (var (name, value) in MoodleParamEncoder.Encode(fields))
                Add(new StringContent(value), $"name=\"{name}\"");

            Add(new StreamContent(file), $"name=\"file\"; filename=\"{MakeSafe(fileName)}\"");
        }

        private void Add(HttpContent content, string disposition)
        {
            content.Headers.ContentType = null;
            content.Headers.TryAddWithoutValidation("Content-Disposition", $"form-data; {disposition}");
            Add(content);
        }

        // A quote or a line break would end the name and start another header
        private static string MakeSafe(string fileName)
            => string.Concat(fileName.Select(x => char.IsControl(x) || x == '"' || x == '\\' ? '_' : x));
    }
}
