
namespace OrderProcessingEngine.Models;

public class ProcessedOrder
{
    public Order Order { get; set; } = null!;

    public Customer Customer { get; set; } = null!;

    public PricingBreakdown Pricing { get; set; } = null!;
}
