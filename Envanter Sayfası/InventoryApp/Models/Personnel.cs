using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    public class Personnel
    {
        public int Id { get; set; }
        public string? FullName { get; set; } = null!;
        public string? Department { get; set; } = null!;
    }
}