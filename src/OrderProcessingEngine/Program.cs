
using OrderProcessingEngine.Services;

var dataDirectory = Path.Combine(
    AppContext.BaseDirectory, "Data");

var jsonDataService = new JsonDataService();
var validationService = new OrderValidationService();

try
{
    var customers = jsonDataService.LoadCustomers(
        Path.Combine(dataDirectory, "customers.json"));

    var orders = jsonDataService.LoadOrders(
        Path.Combine(dataDirectory, "orders.json"));

    Console.WriteLine("JSON data loaded successfully!");

    Console.WriteLine($"Customers loaded: {customers.Count}");
    Console.WriteLine($"Orders loaded: {orders.Count}");

    var customerErrors =
        validationService.ValidateCustomers(customers);

    var orderErrors =
        validationService.ValidateOrders(orders, customers);

    var allErrors = customerErrors.Concat(orderErrors).ToList();

    if (allErrors.Count > 0)
    {
        Console.WriteLine("\nValidation errors found:");

        foreach (var error in allErrors)
        {
            Console.WriteLine($"- {error}");
        }
    }
    else
    {
        Console.WriteLine("\nAll data passed validation!");
    }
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
