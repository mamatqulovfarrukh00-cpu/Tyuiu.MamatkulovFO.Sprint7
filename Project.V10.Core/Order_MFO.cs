using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.V10.Core
{
    public class Order_MFO
    {
        public int OrderId { get; set; }
        public string ClientFullName { get; set; }
        public string AccountNumber { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string OrderNumber { get; set; }
        public System.DateTime ExecutionDate { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalCost => Price * Quantity;

        public object ClientName { get; set; }
        public DateTime OrderDate { get; set; }
        public object Id { get; set; }
    }
}