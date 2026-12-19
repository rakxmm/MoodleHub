using System.Net;
using System.Text;

namespace MoodleHub.Core.Tests
{
    internal class FakeHandler : HttpMessageHandler, IHttpClientFactory
    {
        private readonly Func<RecordedRequest, HttpResponseMessage> _respond;
        private readonly List<RecordedRequest> _requests = [];

        public FakeHandler(Func<RecordedRequest, HttpResponseMessage> respond)
        {
            _respond = respond;
        }

        public IReadOnlyList<RecordedRequest> Requests
        {
            get
            {
                lock (_requests)
                    return _requests.ToList();
            }
        }

        public HttpClient CreateClient(string name) => new(this, disposeHandler: false);

        public static FakeHandler Json(string json) => new(_ => JsonResponse(json));

        public static HttpResponseMessage JsonResponse(string json)
            => new(HttpStatusCode.OK) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        {
            var body = request.Content == null ? "" : await request.Content.ReadAsStringAsync(ct);
            var recorded = new RecordedRequest(request.Method, request.RequestUri!, body);
            lock (_requests)
                _requests.Add(recorded);

            return _respond(recorded);
        }
    }
}
