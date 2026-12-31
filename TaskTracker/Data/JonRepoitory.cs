using System.Text.Json;
using System.Text.Json.Serialization;
namespace TaskTracker.Data;

public class JsonRepository<T> : IRepository<T> where T : class
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };
    private readonly string _path;
    public JsonRepository(string path)
    {
        _path = path;
    }
    public List<T> Load()
    {
        // First run: there is no file yet, and that is not an error.
        if (!File.Exists(_path))
            return new List<T>();
        try
        {
            string json = File.ReadAllText(_path);
            List<T>? items = JsonSerializer.Deserialize<List<T>>(json, Options);
            return items?.Where(item => item is not null).ToList() ?? new List<T>();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException
        or NotSupportedException)
        {
            // Keep a copy of the bad file so no data is lost.
            string backup = $"{_path}.corrupt-{DateTime.Now:yyyyMMddHHmmss}";
            File.Copy(_path, backup, overwrite: true);
            throw new DataFileException(
            $"The data file is damaged. A copy was saved to {backup}", ex);
        }
    }
    public void Save(IEnumerable<T> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_path))!);
        // Write a temporary file first, then swap it in.
        string tempPath = _path + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(items.ToList(), Options));
        File.Move(tempPath, _path, overwrite: true);
    }
}