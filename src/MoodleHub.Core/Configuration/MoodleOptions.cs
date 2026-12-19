namespace MoodleHub.Core.Configuration
{
    public class MoodleOptions
    {
        public const string SectionName = "Moodle";

        public List<MoodleInstance> Instances { get; set; } = [];

        /// <summary>How long course contents stay cached. 0 disables the cache.</summary>
        public int ContentCacheMinutes { get; set; } = 10;

        public int MaxParallelInstances { get; set; } = 4;

        public int MaxParallelRequestsPerInstance { get; set; } = 4;

        public int RequestTimeoutSeconds { get; set; } = 30;
    }
}
