using System.Text.Json.Serialization;

namespace MoodleHub.Desktop.Services
{
    [JsonConverter(typeof(JsonStringEnumConverter<AppTheme>))]
    public enum AppTheme
    {
        System,
        Light,
        Dark,
    }
}
