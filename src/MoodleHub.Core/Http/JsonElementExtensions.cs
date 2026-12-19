using System.Text.Json;

namespace MoodleHub.Core.Http
{
    internal static class JsonElementExtensions
    {
        /// <summary>Text of a property, or null when the json is not an object or has no such text.</summary>
        public static string? GetText(this JsonElement json, string property)
        {
            var value = json.GetProperty(property, JsonValueKind.String);
            return value?.GetString();
        }

        public static JsonElement? GetProperty(this JsonElement json, string property, JsonValueKind kind)
        {
            if (json.ValueKind != JsonValueKind.Object || !json.TryGetProperty(property, out var value))
                return null;

            return value.ValueKind == kind ? value : null;
        }
    }
}
