using System.Text.Json;

namespace EventTicketSystem.Persistence;

public class JsonDatabase
{
    private readonly string _folderPath;
    private readonly string _filePath;

    public JsonDatabase(string folderName)
    {
        var baseDir = AppDomain.CurrentDomain.BaseDirectory;
        var baseDataFolder = Path.Combine(baseDir, folderName);
        var baseFile = Path.Combine(baseDataFolder, "database.json");

        if (File.Exists(baseFile))
        {
            _folderPath = baseDataFolder;
            _filePath = baseFile;
        }
    }

    public AppData Load()
    {
        try
        {
            if (!Directory.Exists(_folderPath))
                Directory.CreateDirectory(_folderPath);

            if (!File.Exists(_filePath))
                return new AppData();

            var json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
                return new AppData();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var data = JsonSerializer.Deserialize<AppData>(json, options);
            return data ?? new AppData();
        }
        catch (JsonException)
        {
            Console.WriteLine("Atentie: fisierul database.json are JSON invalid. Pornesc cu date goale.");
            return new AppData();
        }
        catch (Exception)
        {
            Console.WriteLine("Atentie: nu s-au putut incarca datele. Pornesc cu date goale.");
            return new AppData();
        }
    }

    public void Save(AppData data)
    {
        try
        {
            if (!Directory.Exists(_folderPath))
                Directory.CreateDirectory(_folderPath);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(_filePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Eroare la salvarea datelor: " + ex.Message);
        }
    }
}
