namespace MoodleHub.Core.Configuration
{
    public class MoodleInstance
    {
        public string Name { get; set; } = "";

        public string BaseUrl { get; set; } = "";

        /// <summary>Base URL with a trailing slash, so relative URIs resolve below Moodle's own path.</summary>
        internal Uri BaseUri => new(BaseUrl.TrimEnd('/') + "/", UriKind.Absolute);
    }
}
