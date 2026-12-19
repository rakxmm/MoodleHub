using System.Text.Json;

namespace MoodleHub.Desktop.ViewModels
{
    /// <summary>Remembers what is on the screen, so it is redrawn only when something is different.</summary>
    public class ChangeDetector
    {
        private string? _shown;

        public bool IsNew<T>(T data)
        {
            var json = JsonSerializer.Serialize(data);
            if (json == _shown)
                return false;

            _shown = json;
            return true;
        }

        public void Reset() => _shown = null;
    }
}
