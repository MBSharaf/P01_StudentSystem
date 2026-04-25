using System;
using System.Collections.Generic;
using System.Text;

namespace SolveTask.P02_SalesDatabase.Models
{
    public class Sale
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; }
        public Product Products { get; set; }
        public int ProductId { get; set; }
        public Customer Customers { get; set; } 
        public int CustomerId { get; set; }
        public Store Stores { get; set; } 
        public int StoreId { get; set; }

    }
}
