namespace MoodleHub.Core.Http
{
    /// <summary>An open download. Dispose it to release the connection.</summary>
    public class MoodleFile : IDisposable
    {
        private readonly HttpResponseMessage _response;

        public MoodleFile(HttpResponseMessage response, Stream content, string fileName)
        {
            _response = response;
            Content = content;
            FileName = fileName;
        }

        public Stream Content { get; }

        public string FileName { get; }

        public string ContentType => _response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";

        public long? Length => _response.Content.Headers.ContentLength;

        public void Dispose() => _response.Dispose();
    }
}
