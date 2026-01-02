using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string? Name { get; set; } = null!;
        public ICollection<Product>? Products  { get; set; }
    }
}