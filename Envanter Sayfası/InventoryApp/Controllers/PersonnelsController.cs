using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace InventoryApp.Controllers
{
    public class PersonnelsController : Controller
    {
        private readonly AppDbContext _context;

        public PersonnelsController(AppDbContext context)
        {
            _context = context;
        }

        // 📌 LİSTE
        public IActionResult Index()
        {
            var personnels = _context.Personnels.ToList();
            return View(personnels);
        }

        // 📌 EKLE (POST – AYNI SAYFA)
        [HttpPost]
        public IActionResult Create(Personnel personnel)
        {
            if (!string.IsNullOrEmpty(personnel.FullName))
            {
                _context.Personnels.Add(personnel);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
