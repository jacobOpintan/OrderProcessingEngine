
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

var dataDirectory = Path.Combine(
    AppContext.BaseDirectory, "Data");

var jsonDataService = new JsonDataService();
var validationService = new OrderValidationService();
var pricingService = new PricingService();
var reportingService = new ReportingService();
var reportExportService = new ReportExportService();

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

        return;
    }

    Console.WriteLine("\nAll data passed validation!");

    var processedOrders = new List<ProcessedOrder>();

    Console.WriteLine("\nORDER PRICING RESULTS");

    foreach (var order in orders)
    {
        var customer = customers.First(
            c => c.CustomerId == order.CustomerId);

        var pricing = pricingService.CalculatePricing(
            order, customer);

        processedOrders.Add(new ProcessedOrder
        {
            Order = order,
            Customer = customer,
            Pricing = pricing
        });

        Console.WriteLine($"\nOrder ID: {order.OrderId}");
        Console.WriteLine($"Customer: {customer.Name}");
        Console.WriteLine($"Subtotal: GH₵{pricing.Subtotal:N2}");
        Console.WriteLine($"Bulk Discount: GH₵{pricing.BulkDiscount:N2}");
        Console.WriteLine($"VIP Discount: GH₵{pricing.VipDiscount:N2}");
        Console.WriteLine($"Final Total: GH₵{pricing.FinalTotal:N2}");
    }

    Console.WriteLine("\n========== SALES REPORT ==========");

    var topCustomers =
        reportingService.GetTopCustomers(processedOrders);

    Console.WriteLine("\nTOP CUSTOMERS");

    foreach (var customer in topCustomers)
    {
        Console.WriteLine(
            $"{customer.CustomerName} | " +
            $"Orders: {customer.OrderCount} | " +
            $"Total Spent: GH₵{customer.TotalSpent:N2}");
    }

    var dailySales =
        reportingService.GetSalesPerDay(processedOrders);

    Console.WriteLine("\nSALES PER DAY");

    foreach (var day in dailySales)
    {
        Console.WriteLine(
            $"{day.Date:yyyy-MM-dd} | " +
            $"Orders: {day.OrderCount} | " +
            $"Sales: GH₵{day.TotalSales:N2}");
    }

    Console.WriteLine("\nOVERALL SUMMARY");

    Console.WriteLine(
        $"Total Orders: {reportingService.GetTotalOrderCount(processedOrders)}");

    Console.WriteLine(
        $"Total Revenue: GH₵{reportingService.GetTotalRevenue(processedOrders):N2}");
    var totalRevenue =
    reportingService.GetTotalRevenue(processedOrders);

    var totalOrders =
        reportingService.GetTotalOrderCount(processedOrders);

    var reportDirectory = Path.Combine(
        Directory.GetCurrentDirectory(),
        "src",
        "OrderProcessingEngine",
        "Reports");

    var reportPath = Path.Combine(
        reportDirectory,
        "sales-report.txt");

    reportExportService.ExportReport(
        reportPath,
        topCustomers,
        dailySales,
        totalRevenue,
        totalOrders);

    Console.WriteLine("\nREPORT EXPORTED SUCCESSFULLY!");
    Console.WriteLine($"Report location: {reportPath}");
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
