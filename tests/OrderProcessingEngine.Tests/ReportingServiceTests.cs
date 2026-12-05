
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

namespace OrderProcessingEngine.Tests;

public class ReportingServiceTests
{
    private readonly ReportingService _reportingService = new();

    private List<ProcessedOrder> CreateSampleProcessedOrders()
    {
        var john = new Customer
        {
            CustomerId = 1,
            Name = "John Mensah",
            IsVip = true
        };

        var ama = new Customer
        {
            CustomerId = 2,
            Name = "Ama Boateng",
            IsVip = false
        };

        return new List<ProcessedOrder>
        {
            new()
            {
                Order = new Order
                {
                    OrderId = 1001,
                    CustomerId = 1,
                    OrderDate = new DateTime(2026, 11, 1)
                },
                Customer = john,
                Pricing = new PricingBreakdown
                {
                    Subtotal = 4800m,
                    VipDiscount = 240m
                }
            },
            new()
            {
                Order = new Order
                {
                    OrderId = 1002,
                    CustomerId = 2,
                    OrderDate = new DateTime(2026, 11, 1)
                },
                Customer = ama,
                Pricing = new PricingBreakdown
                {
                    Subtotal = 2100m
                }
            },
            new()
            {
                Order = new Order
                {
                    OrderId = 1003,
                    CustomerId = 1,
                    OrderDate = new DateTime(2026, 11, 2)
                },
                Customer = john,
                Pricing = new PricingBreakdown
                {
                    Subtotal = 9000m,
                    BulkDiscount = 900m,
                    VipDiscount = 450m
                }
            }
        };
    }

    [Fact]
    public void GetTopCustomers_ShouldRankCustomersByTotalSpent()
    {
        var orders = CreateSampleProcessedOrders();

        var result = _reportingService.GetTopCustomers(orders);

        Assert.Equal(2, result.Count);

        Assert.Equal("John Mensah", result[0].CustomerName);
        Assert.Equal(12210m, result[0].TotalSpent);        Assert.Equal(2, result[0].OrderCount);

        Assert.Equal("Ama Boateng", result[1].CustomerName);
        Assert.Equal(2100m, result[1].TotalSpent);
        Assert.Equal(1, result[1].OrderCount);
    }

    [Fact]
    public void GetSalesPerDay_ShouldGroupOrdersByDate()
    {
        var orders = CreateSampleProcessedOrders();

        var result = _reportingService.GetSalesPerDay(orders);

        Assert.Equal(2, result.Count);

        Assert.Equal(new DateTime(2026, 11, 1), result[0].Date);
        Assert.Equal(2, result[0].OrderCount);
        Assert.Equal(6660m, result[0].TotalSales);

        Assert.Equal(new DateTime(2026, 11, 2), result[1].Date);
        Assert.Equal(1, result[1].OrderCount);
        Assert.Equal(7650m, result[1].TotalSales);
    }

    [Fact]
    public void GetTotalRevenue_ShouldCalculateFinalOrderTotals()
    {
        var orders = CreateSampleProcessedOrders();

        var result = _reportingService.GetTotalRevenue(orders);

        Assert.Equal(14310m, result);
    }

    [Fact]
    public void GetTotalOrderCount_ShouldReturnNumberOfOrders()
    {
        var orders = CreateSampleProcessedOrders();

        var result = _reportingService.GetTotalOrderCount(orders);

        Assert.Equal(3, result);
    }

    [Fact]
    public void GetTopCustomers_ShouldReturnEmptyList_WhenNoOrdersExist()
    {
        var result = _reportingService.GetTopCustomers(
            new List<ProcessedOrder>());

        Assert.Empty(result);
    }

    [Fact]
    public void GetSalesPerDay_ShouldReturnEmptyList_WhenNoOrdersExist()
    {
        var result = _reportingService.GetSalesPerDay(
            new List<ProcessedOrder>());

        Assert.Empty(result);
    }

    [Fact]
    public void GetTotalRevenue_ShouldReturnZero_WhenNoOrdersExist()
    {
        var result = _reportingService.GetTotalRevenue(
            new List<ProcessedOrder>());

        Assert.Equal(0m, result);
    }

    [Fact]
    public void GetTopCustomers_ShouldThrowException_WhenCollectionIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _reportingService.GetTopCustomers(null!));
    }

    [Fact]
    public void GetSalesPerDay_ShouldThrowException_WhenCollectionIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _reportingService.GetSalesPerDay(null!));
    }

    [Fact]
    public void GetTotalRevenue_ShouldThrowException_WhenCollectionIsNull()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _reportingService.GetTotalRevenue(null!));
    }
}
