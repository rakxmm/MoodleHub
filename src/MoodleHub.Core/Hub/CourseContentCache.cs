using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MoodleHub.Core.Configuration;
using MoodleHub.Core.Http;
using MoodleHub.Core.Models;

namespace MoodleHub.Core.Hub
{
    public class CourseContentCache
    {
        private readonly IMemoryCache _cache;
        private readonly TimeSpan _maxAge;

        public CourseContentCache(IMemoryCache cache, IOptions<MoodleOptions> options)
        {
            _cache = cache;
            _maxAge = TimeSpan.FromMinutes(options.Value.ContentCacheMinutes);
        }

        /// <param name="refresh">Skips the cache and stores the new contents in it.</param>
        public async Task<IReadOnlyList<CourseSection>> GetAsync(MoodleClient client, long courseId, bool refresh, CancellationToken ct)
        {
            // Visible contents differ per user, and this also makes sure someone is still logged in
            var user = await client.GetSiteInfoAsync(ct: ct);
            var key = (client.Name, user.UserId, courseId);

            if (!refresh && _cache.TryGetValue(key, out IReadOnlyList<CourseSection>? cached) && cached != null)
                return cached;

            var contents = await client.GetCourseContentsAsync(courseId, ct);
            if (_maxAge > TimeSpan.Zero)
                _cache.Set(key, contents, _maxAge);

            return contents;
        }
    }
}
