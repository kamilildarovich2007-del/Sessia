using System.Text;
using System.Text.Json;

namespace BiletApi.models;
public class DbContext
{
    public static DbContext dbContext = new DbContext();
    public string userPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "users.json");
    public string patientPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "patients.json");
    public List<User> users {get;set;}
    public List<Patient> patients {get;set;}
    public DbContext()
    {
        users = LoadList<List<User>>(userPath).GetAwaiter().GetResult();
        patients = LoadList<List<Patient>>(patientPath).GetAwaiter().GetResult();
    }
    public async Task SaveList<T>(string path, T data)
    {
        var option = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        var json = JsonSerializer.Serialize(data, option);
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        await File.WriteAllTextAsync(path, json, Encoding.UTF8);
    }
    public async Task<T> LoadList<T>(string path) where T : new()
    {
        var option = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        if (!File.Exists(path))
        {
            return new T();
        }
        await using var stream = File.OpenRead(path);
        try
        {
            var result= await JsonSerializer.DeserializeAsync<T>(stream, option);
            return result ?? new T();
        }
        catch (JsonException)
        {
            return new T();
        }
    }
}