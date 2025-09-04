using Microsoft.AspNetCore.Mvc;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using System.Linq;

namespace EmployeeManagementSystem.Controllers
{
    public class AdminController : Controller
    {
        // GET: /Admin/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Admin/Register
        [HttpPost]
        public IActionResult Register(AdminUser newAdmin)
        {
            if (ModelState.IsValid)
            {
                // Check if username already exists
                if (AdminService.GetAllAdmins().Any(a => a.username == newAdmin.username))
                {
                    ViewBag.Error = "Username already exists";
                    return View(newAdmin);
                }

                // Register new admin
                AdminService.RegisterAdmin(newAdmin);
                TempData["Success"] = "Registration successful! You can now log in.";
                return RedirectToAction("Login");
            }

            return View(newAdmin);
        }

        // GET: /Admin/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        public IActionResult Login(AdminUser login)
        {
            if (ModelState.IsValid)
            {
                var admin = AdminService.ValidateLogin(login.username, login.password);
                if (admin != null)
                {
                    // Save session for admin
                    HttpContext.Session.SetString("AdminUsername", admin.username);

                    // Redirect to EmployeeController in ViewEmployee
                    return RedirectToAction("ViewEmployee", "Employee");
                }

                ViewBag.Error = "Invalid username or password";
            }

            return View(login);
        }

    }
}

