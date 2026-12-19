using System.Text.Json.Serialization;

namespace MoodleHub.Desktop.Languages
{
    [JsonConverter(typeof(JsonStringEnumConverter<AppLanguage>))]
    public enum AppLanguage
    {
        Slovak,
        English,
    }
}
