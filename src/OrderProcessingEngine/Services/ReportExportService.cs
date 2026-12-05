
using System.Text;
using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class ReportExportService
{
    public void ExportReport(
        string filePath,
        List<CustomerSalesReport> topCustomers,
        List<DailySalesReport> dailySales,
        decimal totalRevenue,
        int totalOrders)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(topCustomers);
        ArgumentNullException.ThrowIfNull(dailySales);

        var report = new StringBuilder();

        report.AppendLine("==================================");
        report.AppendLine("       ORDER PROCESSING REPORT");
        report.AppendLine("==================================");

        report.AppendLine("\nTOP CUSTOMERS");

        foreach (var customer in topCustomers)
        {
            report.AppendLine(
                $"{customer.CustomerName} | " +
                $"Orders: {customer.OrderCount} | " +
                $"Total Spent: GH₵{customer.TotalSpent:N2}");
        }

        report.AppendLine("\nSALES PER DAY");

        foreach (var day in dailySales)
        {
            report.AppendLine(
                $"{day.Date:yyyy-MM-dd} | " +
                $"Orders: {day.OrderCount} | " +
                $"Sales: GH₵{day.TotalSales:N2}");
        }

        report.AppendLine("\nOVERALL SUMMARY");
        report.AppendLine($"Total Orders: {totalOrders}");
        report.AppendLine($"Total Revenue: GH₵{totalRevenue:N2}");

        var directory = Path.GetDirectoryName(filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(filePath, report.ToString());
    }
}
