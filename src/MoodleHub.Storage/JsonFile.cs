using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace MoodleHub.Storage
{
    /// <summary>One object stored in one JSON file.</summary>
    public class JsonFile<T> where T : class, new()
    {
        private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

        private readonly string _path;
        private readonly ILogger _logger;

        public JsonFile(string path, ILogger logger)
        {
            _path = path;
            _logger = logger;
        }

        /// <summary>A new empty object when the file does not exist or is damaged.</summary>
        public T Read()
        {
            if (!File.Exists(_path))
                return new T();

            try
            {
                return JsonSerializer.Deserialize<T>(File.ReadAllText(_path)) ?? new T();
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                _logger.LogWarning(e, "The file {Path} cannot be read and will be ignored.", _path);
                return new T();
            }
        }

        public void Write(T value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);

            // Written next to the file first, so a crash never leaves a half-written one
            var temporary = _path + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(value, Options));

            if (!OperatingSystem.IsWindows())
                File.SetUnixFileMode(temporary, UnixFileMode.UserRead | UnixFileMode.UserWrite);

            File.Move(temporary, _path, overwrite: true);
        }
    }
}
