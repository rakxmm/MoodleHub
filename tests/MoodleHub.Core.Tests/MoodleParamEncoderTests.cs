using MoodleHub.Core.Http;

namespace MoodleHub.Core.Tests
{
    public class MoodleParamEncoderTests
    {
        private static string Encode(Dictionary<string, object?> args)
            => string.Join("&", MoodleParamEncoder.Encode(args).Select(f => $"{f.Key}={f.Value}"));

        [Fact]
        public void Encodes_arrays_with_indexes()
            => Assert.Equal("courseids[0]=5&courseids[1]=7", Encode(new() { ["courseids"] = new[] { 5L, 7L } }));

        [Fact]
        public void Encodes_nested_objects_in_arrays()
            => Assert.Equal(
                "options[0][name]=excludemodules&options[0][value]=1&options[1][name]=ids&options[1][value][0]=3",
                Encode(new()
                {
                    ["options"] = new[]
                    {
                        new Dictionary<string, object?> { ["name"] = "excludemodules", ["value"] = true },
                        new Dictionary<string, object?> { ["name"] = "ids", ["value"] = new[] { 3 } },
                    },
                }));

        [Fact]
        public void Encodes_scalars_and_skips_nulls()
            => Assert.Equal("a=1&b=0&c=1.5&d=1700000000&e=x", Encode(new()
            {
                ["a"] = true,
                ["b"] = false,
                ["c"] = 1.5,
                ["d"] = DateTimeOffset.FromUnixTimeSeconds(1700000000),
                ["e"] = "x",
                ["f"] = null,
            }));
    }
}
