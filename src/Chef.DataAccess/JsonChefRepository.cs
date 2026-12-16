using System.Text.Json;
using System.Text.Json.Nodes;
using Chef.Business.Validation;
namespace Chef.DataAccess;

public sealed class JsonChefRepository(string filePath) : IChefRepository
{
    private readonly string _filePath = Path.GetFullPath(filePath);
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    public ChefData Load()
    {
        if (!File.Exists(_filePath))
        {
            var initial = ChefSeed.Create();
            Save(initial);
            return initial;
        }
        try
        {
            JsonNode document;
            using (var stream = File.OpenRead(_filePath))
                document = JsonNode.Parse(stream) ?? throw new JsonException("Пустой файл.");
            bool upgraded = NormalizeIngredientKinds(document);
            var data = document.Deserialize<ChefData>(Options) ?? throw new JsonException("Пустой файл.");
            data.EnsureValid();
            if (data.Version == 1)
            {
                data = ChefDataMigration.Upgrade(data);
                upgraded = true;
            }
            if (upgraded) Save(data);
            return data;
        }
        catch (Exception ex) when (ex is JsonException or BusinessValidationException or NotSupportedException)
        {
            throw new IOException("Файл данных повреждён или имеет неподдерживаемый формат. Он не был перезаписан. Восстановите файл из резервной копии.", ex);
        }
    }
    // Старые обозначения в JSON преобразуются до чтения бизнес-объектов.
    // Для них не нужны отдельные классы модели.
    private static bool NormalizeIngredientKinds(JsonNode? node)
    {
        bool changed = false;
        if (node is JsonObject item)
        {
            if (item["$kind"] is JsonValue kind && kind.TryGetValue<string>(out string? value) && value is "leafy" or "root")
            {
                item["$kind"] = "fresh";
                changed = true;
            }
            foreach (var child in item) changed |= NormalizeIngredientKinds(child.Value);
        }
        else if (node is JsonArray array)
            foreach (var child in array) changed |= NormalizeIngredientKinds(child);
        return changed;
    }

    public void Save(ChefData data)
    {
        data.EnsureValid();
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        string temporary = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, data, Options);
                stream.Flush(flushToDisk: true);
            }
            File.Move(temporary, _filePath, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
