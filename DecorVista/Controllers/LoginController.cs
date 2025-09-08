using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecorVista.Controllers
{
    public class LoginController : Controller
    {
        private readonly DecorVistaDbContext db;

        public LoginController(DecorVistaDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users
                    .FirstOrDefault(u => u.Email == model.Email && u.PasswordHash == model.Password && u.IsActive == true);

                if (user != null)
                {
                    HttpContext.Session.SetString("UserEmail", user.Email);
                    HttpContext.Session.SetString("UserName", user.Username);
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("Role", user.Role);
                    // TODO: set session/cookie here
                    if (user.Role == "Admin")
                        return RedirectToAction("Index", "Admin");

                    if (user.Role == "Designer" && user.ApprovalStatus == "Approved")
                        return RedirectToAction("Index", "DesignerDashboard");

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid login attempt");
            }

            return View("Index", model);
        }

    public IActionResult Logout()
    {
        // If you are using Session
        HttpContext.Session.Clear();

   

        return RedirectToAction("Index", "Login"); 
    }
    }
}
