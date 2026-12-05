
using OrderProcessingEngine.Models;
using OrderProcessingEngine.Services;

namespace OrderProcessingEngine.Tests;

public class PricingServiceTests
{
    private readonly PricingService _pricingService = new();

    [Fact]
    public void CalculatePricing_ShouldCalculateCorrectSubtotal()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 1,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    Quantity = 1,
                    UnitPrice = 4500m
                },
                new()
                {
                    ProductName = "Mouse",
                    Quantity = 2,
                    UnitPrice = 150m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 1,
            Name = "John Mensah",
            IsVip = false
        };

        // Act
        var result = _pricingService.CalculatePricing(
            order, customer);

        // Assert
        Assert.Equal(4800m, result.Subtotal);
        Assert.Equal(0m, result.TotalDiscount);
        Assert.Equal(4800m, result.FinalTotal);
    }

    [Fact]
    public void CalculatePricing_ShouldApplyVipDiscount()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 2,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    Quantity = 1,
                    UnitPrice = 4500m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 1,
            Name = "John Mensah",
            IsVip = true
        };

        // Act
        var result = _pricingService.CalculatePricing(
            order, customer);

        // Assert
        Assert.Equal(4500m, result.Subtotal);
        Assert.Equal(225m, result.VipDiscount);
        Assert.Equal(4275m, result.FinalTotal);
    }

    [Fact]
    public void CalculatePricing_ShouldApplyBulkDiscount()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 3,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    Quantity = 2,
                    UnitPrice = 4500m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 2,
            Name = "Ama Boateng",
            IsVip = false
        };

        // Act
        var result = _pricingService.CalculatePricing(
            order, customer);

        // Assert
        Assert.Equal(9000m, result.Subtotal);
        Assert.Equal(900m, result.BulkDiscount);
        Assert.Equal(0m, result.VipDiscount);
        Assert.Equal(8100m, result.FinalTotal);
    }

    [Fact]
    public void CalculatePricing_ShouldCombineVipAndBulkDiscounts()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 4,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Laptop",
                    Quantity = 2,
                    UnitPrice = 4500m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 3,
            Name = "Kwame Asante",
            IsVip = true
        };

        // Act
        var result = _pricingService.CalculatePricing(
            order, customer);

        // Assert
        Assert.Equal(9000m, result.Subtotal);
        Assert.Equal(900m, result.BulkDiscount);
        Assert.Equal(450m, result.VipDiscount);
        Assert.Equal(1350m, result.TotalDiscount);
        Assert.Equal(7650m, result.FinalTotal);
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenOrderHasNoItems()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 5,
            Items = new List<OrderItem>()
        };

        var customer = new Customer
        {
            CustomerId = 4,
            Name = "Akosua Owusu",
            IsVip = false
        };

        // Act and Assert
        Assert.Throws<InvalidOperationException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenOrderIsNull()
    {
        // Act and Assert
        Assert.Throws<ArgumentNullException>(() =>
            _pricingService.CalculatePricing(null!, new Customer()));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenCustomerIsNull()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 6,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Mouse",
                    Quantity = 1,
                    UnitPrice = 150m
                }
            }
        };

        // Act and Assert
        Assert.Throws<ArgumentNullException>(() =>
            _pricingService.CalculatePricing(order, null!));
    }


    [Fact]
    public void CalculatePricing_ShouldApplyBulkDiscount_WhenSubtotalIsExactly5000()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 7,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Monitor",
                    Quantity = 1,
                    UnitPrice = 5000m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 5,
            Name = "Test Customer",
            IsVip = false
        };

        // Act
        var result = _pricingService.CalculatePricing(order, customer);

        // Assert
        Assert.Equal(5000m, result.Subtotal);
        Assert.Equal(500m, result.BulkDiscount);
        Assert.Equal(4500m, result.FinalTotal);
    }
 
    [Fact]
    public void CalculatePricing_ShouldNotApplyBulkDiscount_WhenSubtotalIsBelow5000()
    {
        // Arrange
        var order = new Order
        {
            OrderId = 8,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Monitor",
                    Quantity = 1,
                    UnitPrice = 4999m
                }
            }
        };

        var customer = new Customer
        {
            CustomerId = 6,
            Name = "Test Customer",
            IsVip = false
        };

        // Act
        var result = _pricingService.CalculatePricing(order, customer);

        // Assert
        Assert.Equal(4999m, result.Subtotal);
        Assert.Equal(0m, result.BulkDiscount);
        Assert.Equal(4999m, result.FinalTotal);
    }


    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenItemIsNull()
    {
        var order = new Order
        {
            OrderId = 9,
            Items = new List<OrderItem>
            {
                null!
            }
        };

        var customer = new Customer
        {
            CustomerId = 7,
            Name = "Test Customer"
        };

        Assert.Throws<ArgumentException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenProductNameIsEmpty()
    {
        var order = new Order
        {
            OrderId = 10,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "",
                    Quantity = 1,
                    UnitPrice = 100m
                }
            }
        };

        var customer = new Customer();

        Assert.Throws<ArgumentException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenQuantityIsZero()
    {
        var order = new Order
        {
            OrderId = 11,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Mouse",
                    Quantity = 0,
                    UnitPrice = 100m
                }
            }
        };

        var customer = new Customer();

        Assert.Throws<ArgumentException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenQuantityIsNegative()
    {
        var order = new Order
        {
            OrderId = 12,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Mouse",
                    Quantity = -1,
                    UnitPrice = 100m
                }
            }
        };

        var customer = new Customer();

        Assert.Throws<ArgumentException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }

    [Fact]
    public void CalculatePricing_ShouldThrowException_WhenUnitPriceIsZero()
    {
        var order = new Order
        {
            OrderId = 13,
            Items = new List<OrderItem>
            {
                new()
                {
                    ProductName = "Mouse",
                    Quantity = 1,
                    UnitPrice = 0m
                }
            }
        };

        var customer = new Customer();

        Assert.Throws<ArgumentException>(() =>
            _pricingService.CalculatePricing(order, customer));
    }


}
