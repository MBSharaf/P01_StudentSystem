using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SolveTask.P02_SalesDatabase.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        [MaxLength(50)]
        public string Name { get; set; } 
        public int Quantity { get; set; } 
        public decimal Price { get; set; }
        //public int Sales { get; set; } 
        [MaxLength(100)]
        public string Description { get; set; } 
        public ICollection<Sale> Sales { get; set; }

    }
}
