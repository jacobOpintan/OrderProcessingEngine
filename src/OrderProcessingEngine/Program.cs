
using OrderProcessingEngine.Services;

var dataDirectory = Path.Combine(
    AppContext.BaseDirectory, "Data");

var jsonDataService = new JsonDataService();

try
{
    var customers = jsonDataService.LoadCustomers(
        Path.Combine(dataDirectory, "customers.json"));

    var orders = jsonDataService.LoadOrders(
        Path.Combine(dataDirectory, "orders.json"));

    Console.WriteLine("JSON data loaded successfully!");

    Console.WriteLine($"Customers loaded: {customers.Count}");
    Console.WriteLine($"Orders loaded: {orders.Count}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"Missing file: {ex.Message}");
}
catch (InvalidDataException ex)
{
    Console.WriteLine($"Invalid data: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"File reading error: {ex.Message}");
}
