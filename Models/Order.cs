using System;

namespace WpfEfCoreSimpleApp_NET8.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Amount { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
    }
}
