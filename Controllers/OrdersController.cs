
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using FreshMart.Data;

namespace FreshMart.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerUserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var order = _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefault(o =>
                    o.Id == id && o.CustomerUserId == userId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }
    }
}
