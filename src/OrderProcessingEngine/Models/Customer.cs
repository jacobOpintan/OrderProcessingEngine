using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace OrderProcessingEngine.Models;

public class Customer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsVip { get; set; }
}
