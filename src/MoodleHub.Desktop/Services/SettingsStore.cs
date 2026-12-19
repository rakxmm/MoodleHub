using System.IO;
using Microsoft.Extensions.Logging;
using MoodleHub.Storage;

namespace MoodleHub.Desktop.Services
{
    /// <summary>Keeps the settings of the app and writes every change to the disk.</summary>
    public class SettingsStore
    {
        private readonly JsonFile<AppSettings> _file;

        public SettingsStore(string path, ILogger<SettingsStore> logger)
        {
            _file = new JsonFile<AppSettings>(path, logger);
            Settings = _file.Read();
        }

        public AppSettings Settings { get; }

        public void Update(Action<AppSettings> change)
        {
            change(Settings);
            try
            {
                _file.Write(Settings);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The change still applies, it just will not be remembered
            }
        }
    }
}
