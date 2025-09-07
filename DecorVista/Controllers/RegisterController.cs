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
                return View(model);

            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // ⚠️ Plain text (for demo only)
                Role = model.Role,
                ApprovalStatus = model.Role == "Homeowner" ? "Approved" : "Pending",
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            db.Users.Add(user);
            await db.SaveChangesAsync();

            // Add user details
            var userDetail = new UserDetail
            {
                UserId = user.UserId,
       
                ContactNumber = model.Phone,
                Address = model.Address
            };
            db.UserDetails.Add(userDetail);

            // If Designer role → store in InteriorDesigner table (waiting for admin approval)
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

            return RedirectToAction("Login", "Account");
        }


    }
}
