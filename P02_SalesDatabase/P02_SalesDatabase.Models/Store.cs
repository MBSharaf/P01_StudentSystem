using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SolveTask.P02_SalesDatabase.Models
{
    public class Store
    {
        public int StoreId { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }    
        public string Sales { get; set; }    
    }
}
