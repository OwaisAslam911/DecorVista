using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Diagnostics;

namespace DecorVista.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DecorVistaDbContext db;
        private readonly IHttpContextAccessor accessor;

        public HomeController(ILogger<HomeController> logger, DecorVistaDbContext db, IHttpContextAccessor accessor)
        {
            _logger = logger;
            this.db = db;
            this.accessor = accessor;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Gallery()
        {
            var galleries = db.Galleries
                              .Include(g => g.Product)
                              .ToList();
            return View(galleries);
        }
        public IActionResult Products()
        {
            var products = db.Products.ToList();   // ✅ FIXED
            return View(products);
        }

        // Add to Cart
        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var userId = accessor.HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "You must login first.";
                return RedirectToAction("Index", "Login");
            }

            var existing = db.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
            if (existing != null)
            {
                existing.Quantity += 1;
            }
            else
            {
                var cart = new Cart
                {
                    UserId = userId.Value,
                    ProductId = productId,
                    Quantity = 1
                };
                db.Carts.Add(cart);
            }
            db.SaveChanges();

            TempData["Success"] = "Product added to cart!";
            return RedirectToAction("Products");
        }

        // Show Cart
        public IActionResult Cart()
        {
            var userId = accessor.HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Index", "Login");

            var cartItems = db.Carts
                              .Include(c => c.Product)
                              .Where(c => c.UserId == userId)
                              .ToList();

            return View(cartItems);
        }

        public IActionResult RemoveFromCart(int id)
        {
            var item = db.Carts.Find(id);
            if (item != null)
            {
                db.Carts.Remove(item);
                db.SaveChanges();
            }
            return RedirectToAction("Cart");
        }

        public IActionResult Checkout()
        {
            return View();
        }
       

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
