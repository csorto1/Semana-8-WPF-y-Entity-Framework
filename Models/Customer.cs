using System.Collections.Generic;

namespace WpfEfCoreSimpleApp_NET8.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? Phone { get; set; }

        public List<Order> Orders { get; set; } = new();
    }
}
