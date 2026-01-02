using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;



namespace InventoryApp.Controllers
{
    
    //[Route("[controller]")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            
            _context = context;
        }
        

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("user") == null)
                return RedirectToAction("Login", "Account");

            ViewBag.Categories = _context.Categories.ToList();

            var Product = _context.products.ToList();
            return View(Product);

            var products = _context.Products
                .Include(p => p.Category)
                .ToList();

            return View(products);
        }

       [HttpPost]
        public IActionResult Create(Product product)
        {
            Console.WriteLine("CATEGORY ID: " + product.CategoryId);

            if (product.CategoryId == 0)
            {
                return Content("CategoryId = 0 geliyor. View HATALI.");
            }

            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}