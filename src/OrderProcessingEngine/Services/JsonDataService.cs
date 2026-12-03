using System.Text.Json;
using OrderProcessingEngine.Models;
namespace OrderProcessingEngine.Services;

public class JsonDataService
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive=true
    };

    public List<Customer> LoadCustomers(string filePath)
    {
        return LoadData<Customer>(filePath);
    }

    public List<Order> LoadOrders (string filePath)
    {
        return LoadData<Order>(filePath);
    }

    private List<T> LoadData <T> (string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($" The required data file was not found:{filePath}",filePath);
        }
        try
        {
            string json = File.ReadAllText(filePath);

            List<T>? data = JsonSerializer.Deserialize<List<T>>(json, _options);

            if (data is null)
            {
                throw new InvalidDataException($"The file {filePath} contains no valid data.");
            }
            return data;
        }
        catch(JsonException ex)
        {
            throw new InvalidDataException($"The file {filePath} contains invalid JSON.", ex);
        }
    }
    
}
