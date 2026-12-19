using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MoodleHub.Core.Http
{
    /// <summary>
    /// Reading options for Moodle responses. PHP is loose about types, so the same field may arrive
    /// as 1, "1", true or null depending on the Moodle version and plugin.
    /// </summary>
    internal static class MoodleJson
    {
        public static readonly JsonSerializerOptions Options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new IntConverter(),
                new LongConverter(),
                new BoolConverter(),
                new DoubleConverter(),
                new StringConverter(),
                new TimeConverter(),
            },
        };

        /// <summary>Converters read whatever has the meaning of the value; nothing is ever written with them.</summary>
        private abstract class ReadConverter<T> : JsonConverter<T>
        {
            // Null is passed to the converter too, a missing number is 0
            public override bool HandleNull => true;

            public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
                => throw new NotSupportedException();

            protected static string? ReadText(ref Utf8JsonReader reader)
            {
                switch (reader.TokenType)
                {
                    case JsonTokenType.Null:
                        return null;
                    case JsonTokenType.String:
                        return reader.GetString();
                    case JsonTokenType.True:
                        return "true";
                    case JsonTokenType.False:
                        return "false";
                    case JsonTokenType.Number:
                        using (var number = JsonDocument.ParseValue(ref reader))
                            return number.RootElement.GetRawText();
                    default:
                        throw new JsonException($"Expected a simple value but found {reader.TokenType}.");
                }
            }

            // Grades come as 85, "85.00", "" or "-"; everything that is not a number means "no value"
            protected static double? ReadNumber(ref Utf8JsonReader reader)
            {
                var text = ReadText(ref reader);
                if (text == "true")
                    return 1;

                return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;
            }

            // Ids are whole numbers and may be too big for a double
            protected static long ReadWhole(ref Utf8JsonReader reader)
            {
                var copy = reader;
                if (long.TryParse(ReadText(ref copy), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
                    return number;

                return (long)(ReadNumber(ref reader) ?? 0);
            }
        }

        private class IntConverter : ReadConverter<int>
        {
            public override int Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
                => (int)ReadWhole(ref reader);
        }

        private class LongConverter : ReadConverter<long>
        {
            public override long Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
                => ReadWhole(ref reader);
        }

        private class BoolConverter : ReadConverter<bool>
        {
            public override bool Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
                => (ReadNumber(ref reader) ?? 0) != 0;
        }

        private class DoubleConverter : ReadConverter<double?>
        {
            public override double? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
                => ReadNumber(ref reader);
        }

        private class StringConverter : ReadConverter<string?>
        {
            public override string? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
                => ReadText(ref reader);
        }

        private class TimeConverter : ReadConverter<DateTimeOffset?>
        {
            public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
            {
                // Moodle uses 0 for "not set"
                var seconds = ReadWhole(ref reader);
                return seconds == 0 ? null : DateTimeOffset.FromUnixTimeSeconds(seconds);
            }
        }
    }
}
