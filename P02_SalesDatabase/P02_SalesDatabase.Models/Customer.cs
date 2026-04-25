using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SolveTask.P02_SalesDatabase.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(80)]
        public string Email { get; set; }
        public string CreaditCardNumber { get; set; }
        public string Sales { get; set; }

    }
}
