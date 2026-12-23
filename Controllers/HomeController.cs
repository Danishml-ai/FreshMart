
using Microsoft.AspNetCore.Mvc;
using FreshMart.Data;

namespace FreshMart.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products = _context.Products.ToList();

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
