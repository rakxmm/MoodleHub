using System.Collections;
using System.Globalization;

namespace MoodleHub.Core.Http
{
    /// <summary>Flattens nested arguments to PHP form fields: courseids[0]=5, options[0][name]=x.</summary>
    public static class MoodleParamEncoder
    {
        public static IReadOnlyList<KeyValuePair<string, string>> Encode(IReadOnlyDictionary<string, object?> args)
        {
            var fields = new List<KeyValuePair<string, string>>();
            foreach (var (name, value) in args)
                Add(fields, name, value);

            return fields;
        }

        private static void Add(List<KeyValuePair<string, string>> fields, string key, object? value)
        {
            if (value == null)
                return;

            if (value is IReadOnlyDictionary<string, object?> map)
            {
                foreach (var (name, item) in map)
                    Add(fields, $"{key}[{name}]", item);
                return;
            }

            // Text is a list of characters too, but it is one value
            if (value is IEnumerable list && value is not string)
            {
                var index = 0;
                foreach (var item in list)
                    Add(fields, $"{key}[{index++}]", item);
                return;
            }

            fields.Add(new KeyValuePair<string, string>(key, ToText(value)));
        }

        private static string ToText(object value)
            => value switch
            {
                bool flag => flag ? "1" : "0",
                DateTimeOffset time => time.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),
                _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? "",
            };
    }
}
