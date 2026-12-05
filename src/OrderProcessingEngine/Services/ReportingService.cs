
using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class ReportingService
{
    public List<CustomerSalesReport> GetTopCustomers(
        List<ProcessedOrder> processedOrders)
    {
        ArgumentNullException.ThrowIfNull(processedOrders);

        return processedOrders
            .GroupBy(item => new
            {
                item.Customer.CustomerId,
                item.Customer.Name
            })
            .Select(group => new CustomerSalesReport
            {
                CustomerId = group.Key.CustomerId,
                CustomerName = group.Key.Name,
                OrderCount = group.Count(),
                TotalSpent = group.Sum(
                    item => item.Pricing.FinalTotal)
            })
            .OrderByDescending(customer => customer.TotalSpent)
            .ToList();
    }

    public List<DailySalesReport> GetSalesPerDay(
        List<ProcessedOrder> processedOrders)
    {
        ArgumentNullException.ThrowIfNull(processedOrders);

        return processedOrders
            .GroupBy(item => item.Order.OrderDate.Date)
            .Select(group => new DailySalesReport
            {
                Date = group.Key,
                OrderCount = group.Count(),
                TotalSales = group.Sum(
                    item => item.Pricing.FinalTotal)
            })
            .OrderBy(report => report.Date)
            .ToList();
    }

    public decimal GetTotalRevenue(
        List<ProcessedOrder> processedOrders)
    {
        ArgumentNullException.ThrowIfNull(processedOrders);

        return processedOrders.Sum(
            item => item.Pricing.FinalTotal);
    }

    public int GetTotalOrderCount(
        List<ProcessedOrder> processedOrders)
    {
        ArgumentNullException.ThrowIfNull(processedOrders);

        return processedOrders.Count;
    }
}
