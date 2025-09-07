using DecorVista.Models;
using Microsoft.AspNetCore.Mvc;

namespace DecorVista.Controllers
{
    public class AdminController : Controller
    {
        private readonly DecorVistaDbContext db;

        public AdminController(DecorVistaDbContext db)
        {
            this.db = db;
        }
        public IActionResult Index()
        {
            return View();
        }  
        public IActionResult ManageUser()
        {
            return View();
        } 
        public IActionResult DesignerRequests()
        {
            return View();
        }
       
        public IActionResult Products()
        {
            return View();
        }
    }
}
