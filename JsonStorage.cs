using System.Text.Json;

namespace TicketSalesTracking;

public class JsonStorage
{
    private readonly string dataFolder;

    private readonly JsonSerializerOptions options = new()
    {
        WriteIndented = true
    };

    public JsonStorage(string dataFolder = "Data")
    {
        this.dataFolder = dataFolder;
    }

    public void SaveData(List<Event> events, List<Sale> sales)
    {
        string eventsJson = JsonSerializer.Serialize(events, options);
        string salesJson = JsonSerializer.Serialize(sales, options);

        Directory.CreateDirectory(dataFolder);

        File.WriteAllText(
            Path.Combine(dataFolder, "events.json"),
            eventsJson
        );

        File.WriteAllText(
            Path.Combine(dataFolder, "sales.json"),
            salesJson
        );
    }
        public List<Event> LoadEvents()
    {
        string filePath = Path.Combine(dataFolder, "events.json");

        return LoadList<Event>(filePath);
    }

    public List<Sale> LoadSales()
    {
        string filePath = Path.Combine(dataFolder, "sales.json");

        return LoadList<Sale>(filePath);
    }

    private List<T> LoadList<T>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        string json = File.ReadAllText(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException(
                $"The file '{filePath}' is empty."
            );
        }

        return JsonSerializer.Deserialize<List<T>>(json, options)
            ?? throw new InvalidDataException(
                $"The file '{filePath}' contains null instead of a list."
            );
    }
}