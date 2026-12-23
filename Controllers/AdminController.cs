
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using FreshMart.Data;
using FreshMart.Models;

namespace FreshMart.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalProducts = _context.Products.Count();
            ViewBag.TotalOrders = _context.Orders.Count();
            ViewBag.PendingOrders = _context.Orders
                .Count(o => o.Status == "Pending");

            ViewBag.TotalSales = _context.Orders
                .Where(o => o.Status == "Received")
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            var orders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToList();

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateOrderStatus(int id, string status)
        {
            var allowedStatuses = new[] { "Pending", "Received" };

            if (!allowedStatuses.Contains(status))
                return BadRequest();

            var order = _context.Orders.Find(id);

            if (order == null)
                return NotFound();

            order.Status = status;
            _context.SaveChanges();

            TempData["Success"] = "Order status updated successfully!";

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _context.Products.Add(product);
            _context.SaveChanges();

            TempData["Success"] = "Product added successfully!";

            return RedirectToAction("Index");
        }

    }
}
