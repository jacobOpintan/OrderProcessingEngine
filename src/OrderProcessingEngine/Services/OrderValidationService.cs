
using OrderProcessingEngine.Models;

namespace OrderProcessingEngine.Services;

public class OrderValidationService
{
    public List<string> ValidateCustomers(List<Customer> customers)
    {
        var errors = new List<string>();

        if (customers is null)
        {
            errors.Add("Customer collection cannot be null.");
            return errors;
        }

        // Check for null entries before accessing customer properties.
        if (customers.Any(customer => customer is null))
        {
            errors.Add("Customer collection contains a null entry.");
        }

        var validCustomers = customers
            .Where(customer => customer is not null)
            .ToList();

        var duplicateIds = validCustomers
            .GroupBy(customer => customer.CustomerId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        foreach (var id in duplicateIds)
        {
            errors.Add($"Duplicate customer ID: {id}");
        }

        foreach (var customer in validCustomers)
        {
            if (customer.CustomerId <= 0)
            {
                errors.Add(
                    $"Invalid customer ID: {customer.CustomerId}");
            }

            if (string.IsNullOrWhiteSpace(customer.Name))
            {
                errors.Add(
                    $"Customer {customer.CustomerId} has no name.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email) ||
                !customer.Email.Contains('@'))
            {
                errors.Add(
                    $"Customer {customer.CustomerId} has an invalid email.");
            }
        }

        return errors;
    }

    public List<string> ValidateOrders(
        List<Order> orders,
        List<Customer> customers)
    {
        var errors = new List<string>();

        if (orders is null || customers is null)
        {
            errors.Add("Orders and customers cannot be null.");
            return errors;
        }

        if (orders.Any(order => order is null))
        {
            errors.Add("Orders collection contains a null entry.");
        }

        var validOrders = orders
            .Where(order => order is not null)
            .ToList();

        var customerIds = customers
            .Where(customer => customer is not null)
            .Select(customer => customer.CustomerId)
            .ToHashSet();

        var duplicateOrderIds = validOrders
            .GroupBy(order => order.OrderId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key);

        foreach (var id in duplicateOrderIds)
        {
            errors.Add($"Duplicate order ID: {id}");
        }

        foreach (var order in validOrders)
        {
            if (order.OrderId <= 0)
            {
                errors.Add($"Invalid order ID: {order.OrderId}");
            }

            if (!customerIds.Contains(order.CustomerId))
            {
                errors.Add(
                    $"Order {order.OrderId} references an unknown customer.");
            }

            if (order.OrderDate == default)
            {
                errors.Add(
                    $"Order {order.OrderId} has an invalid date.");
            }

            if (order.Items is null || order.Items.Count == 0)
            {
                errors.Add(
                    $"Order {order.OrderId} contains no items.");

                continue;
            }

            foreach (var item in order.Items)
            {
                if (item is null)
                {
                    errors.Add(
                        $"Order {order.OrderId} contains a null item.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(item.ProductName))
                {
                    errors.Add(
                        $"Order {order.OrderId} contains an item without a product name.");
                }

                if (item.Quantity <= 0)
                {
                    errors.Add(
                        $"Order {order.OrderId} has an invalid quantity.");
                }

                if (item.UnitPrice <= 0)
                {
                    errors.Add(
                        $"Order {order.OrderId} has an invalid unit price.");
                }
            }
        }

        return errors;
    }
}
