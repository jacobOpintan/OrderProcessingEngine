
namespace OrderProcessingEngine.Models;

public class DailySalesReport
{
    public DateTime Date { get; set; }

    public int OrderCount { get; set; }

    public decimal TotalSales { get; set; }
}
