
namespace OrderProcessingEngine.Models;

public class PricingBreakdown
{
    public decimal Subtotal { get; set; }

    public decimal BulkDiscount { get; set; }

    public decimal VipDiscount { get; set; }

    public decimal TotalDiscount =>
        BulkDiscount + VipDiscount;

    public decimal FinalTotal =>
        Subtotal - TotalDiscount;
}
