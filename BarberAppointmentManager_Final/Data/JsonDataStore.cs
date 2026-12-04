using System.Text.Json;

namespace BarberAppointmentManager.Data;

/// <summary>Stores each collection as an indented JSON file under %LOCALAPPDATA%.</summary>
public class JsonDataStore : IDataStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string directory;

    public JsonDataStore(string? directory = null)
    {
        this.directory = directory ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "BarberAppointmentManager", "Data");
        Directory.CreateDirectory(this.directory);
    }

    public List<T> LoadList<T>(string name) => Load(name, () => new List<T>());

    public T Load<T>(string name, Func<T> createDefault)
    {
        string path = Path.Combine(directory, name);
        if (!File.Exists(path)) return createDefault();
        try
        {
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? createDefault();
        }
        catch (JsonException)
        {
            // Keep the unreadable file for inspection instead of silently overwriting it.
            File.Move(path, path + ".corrupt-" + DateTime.Now.ToString("yyyyMMddHHmmss"), true);
            return createDefault();
        }
    }

    public void Save<T>(string name, T item)
    {
        string path = Path.Combine(directory, name);
        string temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(item, Options));
        File.Move(temp, path, true); // write-then-replace so a crash never leaves a half-written file
    }
}
