using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace InventoryApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
    }
}
