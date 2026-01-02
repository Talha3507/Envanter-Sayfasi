using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using InventoryApp.Data;


public class AccountController : Controller
{
    private readonly AppDbContext _context;

    public AccountController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // 🔥 her şeyi temizler
            return RedirectToAction("Login", "Account");
        }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var user = _context.Users
            .FirstOrDefault(x => x.Username == username && x.Password == password);

        if (user == null)
        {
            ViewBag.Error = "Kullanıcı adı veya şifre yanlış";
            return View();
        }

        HttpContext.Session.SetString("user", username);
        return RedirectToAction("Index", "Products");
    }

}