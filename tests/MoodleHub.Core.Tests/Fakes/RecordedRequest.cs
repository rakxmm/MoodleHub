using System.Net;

namespace MoodleHub.Core.Tests
{
    internal record RecordedRequest(HttpMethod Method, Uri Uri, string Body)
    {
        /// <summary>Form fields of the body, URL-decoded.</summary>
        public Dictionary<string, string> Form => Body
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Select(pair => pair.Split('=', 2))
            .ToDictionary(pair => WebUtility.UrlDecode(pair[0]), pair => WebUtility.UrlDecode(pair[1]));

        public string Function => Form["wsfunction"];
    }
}
