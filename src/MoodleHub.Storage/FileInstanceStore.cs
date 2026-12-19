using Microsoft.Extensions.Logging;
using MoodleHub.Core.Configuration;

namespace MoodleHub.Storage
{
    /// <summary>JSON file with the instances added in the app.</summary>
    public class FileInstanceStore : IInstanceStore
    {
        private readonly JsonFile<List<MoodleInstance>> _file;
        private readonly ILogger<FileInstanceStore> _logger;

        public FileInstanceStore(string path, ILogger<FileInstanceStore> logger)
        {
            _file = new JsonFile<List<MoodleInstance>>(path, logger);
            _logger = logger;
        }

        public IReadOnlyList<MoodleInstance> Load()
            => _file.Read().Where(IsValid).ToList();

        public void Save(IReadOnlyList<MoodleInstance> instances)
            => _file.Write(instances.ToList());

        // Someone may have edited the file, and one bad entry must not stop the whole application
        private bool IsValid(MoodleInstance instance)
        {
            var result = new MoodleOptionsValidator().Validate(null, new MoodleOptions { Instances = [instance] });
            if (result.Failed)
                _logger.LogWarning("Skipping a stored instance: {Reason}", result.FailureMessage);

            return result.Succeeded;
        }
    }
}
