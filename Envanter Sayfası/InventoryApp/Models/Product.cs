using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryApp.Models
{
    public class Product
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Stock { get; set; }

    // ⚠️ BUNUN NULL OLMASI YASAK
    public int CategoryId { get; set; }

    public Category Category { get; set; }
}

}