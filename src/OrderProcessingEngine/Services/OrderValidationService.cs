using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class OrderValidationService
{
    public List<string> ValidateCustomers(List<Customer> customers)
    {
        var errors = new List<string>();

        if (customers is null)
        {
            errors.Add("Customer collection cannot be null");
            return errors;
        }

        var duplicateIds = customers.GroupBy(c => c.CustomerId)
                                    .Where(group => group.Count()>1)
                                    .Select(group => group.Key);
        
        foreach (var id in duplicateIds)
        {
            errors.Add($"Duplicate customer ID: {id}");
        }

        foreach (var customer in customers)
        {
            if (customer is null)
            {
                errors.Add("Customer entry cannot be null.");
                continue;
            }
            if (customer.CustomerId <= 0)
            {
                errors.Add($"Invalid customer ID: {customer.CustomerId}");
            }

            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                errors.Add($"Customer {customer.CustomerId} has no name.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email) || !customer.Email.Contains('@')){
                errors.Add($"Customer {customer.CustomerId} has an invalid email");
            }
        }
        return errors;

        
    }

    public List<string> ValidateOrders(List<Order> orders, List<Customer> customers)
    {
        var errors = new List<string>();
        if (orders is null || customers is null)
        {
            errors.Add("Orders and customers cannot be null");
            return errors;
        }

        var customerIds= customers.Select(c=> c.CustomerId).ToHashSet();

        var duplicateOrderIds = orders.GroupBy(o =>o.OrderId).Where(group =>group.Count()>1).Select(group => group.Key);

        foreach (var id in duplicateOrderIds)
        {
            errors.Add($"Duplicate order ID: {id}");
        }
        foreach (var order in orders)
        {
            if (order is null)
            {
                errors.Add("Order entry cannot be null.");
                continue;
            }
            if (order.OrderId <= 0)
            {
                errors.Add($"Invalid order ID: {order.OrderId}");

            }

            if (!customerIds.Contains(order.CustomerId))
            {
                errors.Add($"Order {order.OrderId} references an unknown customer");
            }

            if (order.OrderDate == default)
            {
                errors.Add($"Order {order.OrderId} has an invalid date. " );
            }

            if (order.Items is null || order.Items.Count == 0)
            {
                errors.Add($"Order {order.OrderId} contains no items");
                continue;
            }

            foreach (var item in order.Items)
            {
                if (item is null)
                {
                    errors.Add($"Order {order.OrderId} contains a null item.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(item.ProductName))
                {
                    errors.Add($"Order {order.OrderId} contains an item without a product name. ");
                }
                if (item.Quantity <= 0)
                {
                    errors.Add($"Order {order.OrderId} has an invalid quantity.");
                }
                if (item.UnitPrice <= 0)
                {
                    errors.Add($"Order {order.OrderId} has an invalid unit price.");
                }
            }
        }

        return errors;
    }
}
