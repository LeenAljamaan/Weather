using Microsoft.AspNetCore.Mvc;
using BCrypt.Net;

namespace Assignment.Controllers;

public class AccountController : Controller {
    // Simulated hash for 'Admin123'
    private readonly string _adminHash = BCrypt.Net.BCrypt.HashPassword("Admin123");

    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Login(string Username, string Password)
    {
        // 1. Check if matching entry in DB
        if (Username?.ToLower() == "admin" && BCrypt.Net.BCrypt.Verify(Password, _adminHash))        {
            // Store User in session
            HttpContext.Session.SetString("UserName", Username);
            return RedirectToAction("Search", "Weather");
        }

        // 2. If wrong, stay on the same page and show the specific error
        ViewBag.Error = "Username or password is wrong"; 
        return View("Index"); 
    }
}