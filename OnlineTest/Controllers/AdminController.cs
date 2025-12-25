using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTest.Data;
using OnlineTest.Models;

namespace OnlineTest.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("Role") == "admin";
        }

        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Auth");

            var users = _context.Users.ToList();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateRole(int userId, string role)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Auth");

            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.Role = role;
                _context.SaveChanges();
                TempData["Message"] = $"Role updated to {role} for {user.Username}";
            }
            return RedirectToAction("Dashboard");
        }
    }
}