
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

namespace OrderProcessingEngine.Tests;

public class ReportExportServiceTests
{
    private readonly ReportExportService _exportService = new();

    [Fact]
    public void ExportReport_ShouldCreateReportFile()
    {
        var directory = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString());

        var filePath = Path.Combine(
            directory, "sales-report.txt");

        var customers = new List<CustomerSalesReport>
        {
            new()
            {
                CustomerId = 1,
                CustomerName = "John Mensah",
                OrderCount = 2,
                TotalSpent = 12210m
            }
        };

        var dailySales = new List<DailySalesReport>
        {
            new()
            {
                Date = new DateTime(2026, 11, 1),
                OrderCount = 2,
                TotalSales = 6660m
            }
        };

        try
        {
            _exportService.ExportReport(
                filePath,
                customers,
                dailySales,
                12210m,
                2);

            Assert.True(File.Exists(filePath));

            var content = File.ReadAllText(filePath);

            Assert.Contains("ORDER PROCESSING REPORT", content);
            Assert.Contains("John Mensah", content);
            Assert.Contains("Total Orders: 2", content);
            Assert.Contains("Total Revenue: GH₵12,210.00", content);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }

    [Fact]
    public void ExportReport_ShouldThrowException_WhenFilePathIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            _exportService.ExportReport(
                "",
                new List<CustomerSalesReport>(),
                new List<DailySalesReport>(),
                0m,
                0));
    }

    [Fact]
    public void ExportReport_ShouldThrowException_WhenCustomersAreNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _exportService.ExportReport(
                "report.txt",
                null!,
                new List<DailySalesReport>(),
                0m,
                0));
    }

    [Fact]
    public void ExportReport_ShouldThrowException_WhenDailySalesAreNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _exportService.ExportReport(
                "report.txt",
                new List<CustomerSalesReport>(),
                null!,
                0m,
                0));
    }
}
