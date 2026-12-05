
using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class PricingService
{
    private const decimal BulkDiscountRate = 0.10m;
    private const decimal VipDiscountRate = 0.05m;
    private const decimal BulkPurchaseThreshold = 5000m;

    public PricingBreakdown CalculatePricing(
        Order order,
        Customer customer)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(customer);

        if (order.Items is null || order.Items.Count == 0)
        {
            throw new InvalidOperationException(
                "Cannot calculate an order without items.");
        }

        foreach (var item in order.Items)
        {
            if (item is null)
            {
                throw new ArgumentException(
                    "Order contains a null item.", nameof(order));
            }

            if (string.IsNullOrWhiteSpace(item.ProductName))
            {
                throw new ArgumentException(
                    "Every order item must have a product name.",
                    nameof(order));
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Item quantity must be greater than zero.",
                    nameof(order));
            }

            if (item.UnitPrice <= 0)
            {
                throw new ArgumentException(
                    "Item unit price must be greater than zero.",
                    nameof(order));
            }
        }

        decimal subtotal = order.Items.Sum(
            item => item.Quantity * item.UnitPrice);

        decimal bulkDiscount = subtotal >= BulkPurchaseThreshold
            ? subtotal * BulkDiscountRate
            : 0m;

        decimal vipDiscount = customer.IsVip
            ? subtotal * VipDiscountRate
            : 0m;

        return new PricingBreakdown
        {
            Subtotal = subtotal,
            BulkDiscount = bulkDiscount,
            VipDiscount = vipDiscount
        };
    }
}
