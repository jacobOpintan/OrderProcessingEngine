
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

namespace OrderProcessingEngine.Tests;

public class OrderValidationServiceTests
{
    private readonly OrderValidationService _validationService = new();

    [Fact]
    public void ValidateCustomers_ShouldReportError_WhenCustomerEntryIsNull()
    {
        var customers = new List<Customer>
        {
            null!
        };

        var result = _validationService.ValidateCustomers(customers);

        Assert.Contains(
            result,
            error => error.Contains("null entry"));
    }

    [Fact]
    public void ValidateCustomers_ShouldDetectDuplicateIds()
    {
        var customers = new List<Customer>
        {
            new()
            {
                CustomerId = 1,
                Name = "John",
                Email = "john@example.com"
            },
            new()
            {
                CustomerId = 1,
                Name = "Ama",
                Email = "ama@example.com"
            }
        };

        var result = _validationService.ValidateCustomers(customers);

        Assert.Contains(
            result,
            error => error.Contains("Duplicate customer ID: 1"));
    }

    [Fact]
    public void ValidateOrders_ShouldReportError_WhenOrderEntryIsNull()
    {
        var orders = new List<Order>
        {
            null!
        };

        var customers = new List<Customer>();

        var result = _validationService.ValidateOrders(
            orders, customers);

        Assert.Contains(
            result,
            error => error.Contains("null entry"));
    }

    [Fact]
    public void ValidateOrders_ShouldReportError_WhenOrderItemIsNull()
    {
        var orders = new List<Order>
        {
            new()
            {
                OrderId = 1,
                CustomerId = 1,
                OrderDate = new DateTime(2026, 11, 1),
                Items = new List<OrderItem>
                {
                    null!
                }
            }
        };

        var customers = new List<Customer>
        {
            new()
            {
                CustomerId = 1,
                Name = "John",
                Email = "john@example.com"
            }
        };

        var result = _validationService.ValidateOrders(
            orders, customers);

        Assert.Contains(
            result,
            error => error.Contains("null item"));
    }

    [Fact]
    public void ValidateOrders_ShouldHandleNullCustomerEntry()
    {
        var orders = new List<Order>
        {
            new()
            {
                OrderId = 1,
                CustomerId = 1,
                OrderDate = new DateTime(2026, 11, 1),
                Items = new List<OrderItem>
                {
                    new()
                    {
                        ProductName = "Mouse",
                        Quantity = 1,
                        UnitPrice = 100m
                    }
                }
            }
        };

        var customers = new List<Customer>
        {
            null!
        };

        var result = _validationService.ValidateOrders(
            orders, customers);

        Assert.Contains(
            result,
            error => error.Contains("unknown customer"));
    }
}
