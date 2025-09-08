using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.EntityFrameworkCore;

namespace DecorVista.Controllers
{
    public class RegisterController : Controller
    {
        private readonly DecorVistaDbContext db;

        public RegisterController(DecorVistaDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model); // 👈 go back to Index.cshtml

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View("Index", model); // 👈 same here
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // ⚠ plain text
                Role = model.Role,
                ApprovalStatus = model.Role == "Homeowner" ? "Approved" : "Pending",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            var userDetail = new UserDetail
            {
                UserId = user.UserId,
                ContactNumber = model.Phone,
                Address = model.Address
            };
            db.UserDetails.Add(userDetail);

            if (model.Role == "Designer")
            {
                var designer = new InteriorDesigner
                {
                    UserId = user.UserId,
                    YearsOfExperience = model.Experience ?? 0,
                    Specialization = model.Specialization,
                    Portfolio = model.Portfolio
                };
                db.InteriorDesigners.Add(designer);
            }

            await db.SaveChangesAsync();

            return RedirectToAction("Index", "Login");
        }



    }
}
