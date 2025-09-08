using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DecorVista.Controllers
{
    public class AdminController : Controller
    {
        private readonly DecorVistaDbContext db;
        private readonly IHttpContextAccessor accessor;
        private readonly IWebHostEnvironment env;

        public AdminController(DecorVistaDbContext db, IHttpContextAccessor accessor, IWebHostEnvironment env)
        {
            this.db = db;
            this.accessor = accessor;
            this.env = env;
        }

        // Dashboard
        public IActionResult Index()
        {
            var usercount = db.Users.Count();
            ViewBag.userCount = usercount;
            var requestCount = db.Users
                         .Where(u => u.ApprovalStatus == "pending" && u.Role == "Designer")
                         .Count();
            ViewBag.requestCount = requestCount;
            return View();
        }

        // List all users with details
        public IActionResult ManageUser()
        {
            var users = (from u in db.Users
                         join d in db.UserDetails on u.UserId equals d.UserId
                         select new UserViewModel
                         {
                             UserId = u.UserId,
                             Username = u.Username,
                             Email = u.Email,
                             Role = u.Role,
                             IsActive = u.IsActive ?? false,   // 👈 FIX
                             FirstName = d.FirstName,
                             LastName = d.LastName,
                             ContactNumber = d.ContactNumber,
                             Address = d.Address,
                             Password = u.PasswordHash
                         }).ToList();

            return View(users);
        }

        // Create new user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUser(UserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                TempData["Error"] = "Password is required.";
                return RedirectToAction("ManageUser");
            }

            if (model.Password != model.ConfirmPassword)
            {
                TempData["Error"] = "Passwords do not match.";
                return RedirectToAction("ManageUser");
            }

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // plain text for now
                Role = string.IsNullOrWhiteSpace(model.Role) ? "Homeowner" : model.Role,
                ApprovalStatus = "Pending",
                IsActive = model.IsActive
            };
            db.Users.Add(user);
            db.SaveChanges();

            var details = new UserDetail
            {
                UserId = user.UserId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                ContactNumber = model.ContactNumber,
                Address = model.Address
            };
            db.UserDetails.Add(details);
            db.SaveChanges();

            TempData["Success"] = "User created successfully.";
            return RedirectToAction("ManageUser");
        }

        // Edit existing user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(UserViewModel model)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == model.UserId);
            var details = db.UserDetails.FirstOrDefault(d => d.UserId == model.UserId);

            if (user == null || details == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("ManageUser");
            }

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                if (model.Password != model.ConfirmPassword)
                {
                    TempData["Error"] = "Passwords do not match.";
                    return RedirectToAction("ManageUser");
                }
                user.PasswordHash = model.Password;
            }

            user.Username = model.Username;
            user.Email = model.Email;
            user.Role = model.Role ?? user.Role;
            user.IsActive = model.IsActive;

            details.FirstName = model.FirstName;
            details.LastName = model.LastName;
            details.ContactNumber = model.ContactNumber;
            details.Address = model.Address;

            db.SaveChanges();

            TempData["Success"] = "User updated successfully.";
            return RedirectToAction("ManageUser");
        }

        // Soft delete user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == id);
            if (user != null)
            {
                user.IsActive = false;
                db.SaveChanges();
                TempData["Success"] = "User deleted (soft) successfully.";
            }
            else
            {
                TempData["Error"] = "User not found.";
            }

            return RedirectToAction("ManageUser");
        }

        // Other admin pages
        public IActionResult DesignerRequests()
        {
            var requests = db.Users
                .Where(u => u.Role == "Designer" && u.ApprovalStatus == "Pending")
                .ToList();

            return View(requests);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveRequest(int id)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == id && u.Role == "Designer");
            if (user == null) return NotFound();

            user.ApprovalStatus = "Approved"; // ✅ use ApprovalStatus
            db.SaveChanges();

            TempData["Success"] = "Designer approved successfully.";
            return RedirectToAction("DesignerRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeclineRequest(int id)
        {
            var user = db.Users.FirstOrDefault(u => u.UserId == id && u.Role == "Designer");
            if (user == null) return NotFound();

            user.ApprovalStatus = "Declined"; // ✅ use ApprovalStatus
            db.SaveChanges();

            TempData["Error"] = "Designer request declined.";
            return RedirectToAction("DesignerRequests");
        }

        public IActionResult Products()
        {
            ViewBag.Categories = db.Categories.ToList(); // For dropdown
            var products = db.Products.Include(p => p.ProductCategories).ThenInclude(pc => pc.Category).ToList();
            return View(products);
        }

        [HttpPost]
        public IActionResult SaveProducts(Product product, IFormFile imageFile, List<int> categoryIds)
        {
            if (imageFile != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var path = Path.Combine(env.WebRootPath, "uploads", fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }
                product.Image = fileName;
            }

            if (product.ProductId == 0)
            {
                // CREATE
                db.Products.Add(product);
                db.SaveChanges();

                // Save Product-Categories
                foreach (var catId in categoryIds)
                {
                    db.ProductCategories.Add(new ProductCategory { ProductId = product.ProductId, CategoryId = catId });
                }
                db.SaveChanges();
            }
            else
            {
                // UPDATE
                db.Products.Update(product);

                // Remove old categories
                var oldCategories = db.ProductCategories.Where(pc => pc.ProductId == product.ProductId);
                db.ProductCategories.RemoveRange(oldCategories);
                db.SaveChanges();

                // Add new categories
                foreach (var catId in categoryIds)
                {
                    db.ProductCategories.Add(new ProductCategory { ProductId = product.ProductId, CategoryId = catId });
                }
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // Get product data for edit
        public IActionResult EditProducts(int id)
        {
            var product = db.Products
                             .Include(p => p.ProductCategories)
                             .FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();

            ViewBag.Categories = db.Categories.ToList();
            ViewBag.SelectedCategories = product.ProductCategories.Select(pc => pc.CategoryId).ToList();

            return View("Index", db.Products.Include(p => p.ProductCategories).ThenInclude(pc => pc.Category).ToList());
        }


        public IActionResult Categories()
        {
            var categories = db.Categories.ToList();
            return View(categories);
        }

        // Handle Create and Update
        [HttpPost]
        public IActionResult SaveCategories(Category category)
        {
            if (category.CategoryId == 0)
            {
                // CREATE
                db.Categories.Add(category);
            }
            else
            {
                // UPDATE
                db.Categories.Update(category);
            }
            db.SaveChanges();
            return RedirectToAction("Categories");
        }

        // Get category data for edit
        public IActionResult EditCategories(int id)
        {
            var category = db.Categories.Find(id);
            if (category == null) return NotFound();

            ViewBag.EditCategory = category;

            var categories = db.Categories.ToList();
            return View("Categories", categories);
        }

        // Delete category
        public IActionResult Delete(int id)
        {
            var category = db.Categories.Find(id);
            if (category != null)
            {
                db.Categories.Remove(category);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }


        public IActionResult Gallery()
        {
            {
                ViewBag.Products = db.Products.ToList();
                var galleries = db.Galleries
                                   .Include(g => g.Product)
                                   .ToList();
                return View(galleries);
            }
        }
        // CREATE + UPDATE
        [HttpPost]
        public async Task<IActionResult> SaveGallery(Gallery model, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                model.Image = fileName;
            }

            if (model.GalleryId == 0)
            {
                db.Galleries.Add(model);
            }
            else
            {
                var existing = db.Galleries.Find(model.GalleryId);
                if (existing != null)
                {
                    existing.Caption = model.Caption;
                    existing.Category = model.Category;
                    existing.Theme = model.Theme;
                    existing.ColorScheme = model.ColorScheme;
                    if (!string.IsNullOrEmpty(model.Image)) // update only if new image uploaded
                        existing.Image = model.Image;
                }
            }

            await db.SaveChangesAsync();
            return RedirectToAction("Gallery");
        }

        // EDIT
        public IActionResult EditGallery(int id)
        {
            var gallery = db.Galleries.Find(id);
            if (gallery == null) return RedirectToAction("Gallery");

            ViewBag.Products = db.Products.ToList();
            ViewBag.EditGallery = gallery;

            var galleries = db.Galleries.Where(g => g.IsActive).ToList();
            return View("Gallery", galleries);
        }

        // DELETE (soft delete)

        public IActionResult DeleteCategories(int id)
        {
            var gallery = db.Galleries.Find(id);
            if (gallery != null)
            {
                gallery.IsActive = false;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}

