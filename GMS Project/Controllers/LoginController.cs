using GMS_Project.Models;
using GMS_Project.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GMS_Project.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserDB _db; // <-- declare _db here

        // Inject DbContext through constructor
        public LoginController(UserDB db)
        {
            _db = db;
        }

        // GET: Login page
        public IActionResult Index()
        {
            // Check if user is already logged in
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")))
            {
                return View();
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }


        // POST: Handle login
        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _db.Users.FirstOrDefault(u => u.Email == model.Email);

            if (user == null || user.Password != model.Password)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }
            HttpContext.Session.SetString("UserEmail", user.Email ?? "");
            HttpContext.Session.SetString("UserRole", user.Role ?? "");
            HttpContext.Session.SetString("UserName", user.Name ?? "");


            return RedirectToAction("Index", "Home");
        }
    }
}
