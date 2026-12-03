using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrderProcessingEngine.Models
{
    public class Order
    {
        public int OrderId {get; set;}
        public int CustomerId {get; set;}
        public DateTime OrderDate {get; set;}
        public List<OrderItem> Items {get; set;}= new();
    }
}