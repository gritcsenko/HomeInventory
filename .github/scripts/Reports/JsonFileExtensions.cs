using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace HomeInventory.Scripts.Reports;

public static class JsonFileExtensions
{
    extension<T>(JsonTypeInfo<T> type)
    {
        public async Task<T> ReadFileAsync(string path, CancellationToken cancellationToken = default)
        {
            await using var file = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync(file, type, cancellationToken) ?? throw new JsonException($"The file {path} contains null.");
        }
    }
}
