
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Security.Claims;
using FreshMart.Data;
using FreshMart.Models;

namespace FreshMart.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new CheckoutViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var cartJson = HttpContext.Session.GetString("ShoppingCart");

            var cart = string.IsNullOrEmpty(cartJson)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cartJson);

            if (cart == null || cart.Count == 0)
            {
                ModelState.AddModelError("", "Your cart is empty.");
                return View("Index", model);
            }

            foreach (var item in cart)
            {
                var product = _context.Products
                    .FirstOrDefault(p => p.Id == item.ProductId);

                if (product == null || product.Stock < item.Quantity)
                {
                    ModelState.AddModelError("",
                        $"Insufficient stock for {item.ProductName}.");
                    return View("Index", model);
                }
            }

            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var order = new Order
                {
                    CustomerName = model.CustomerName,

                    CustomerUserId = User.FindFirstValue(
                        ClaimTypes.NameIdentifier),

                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    TotalAmount = cart.Sum(item => item.Price * item.Quantity),
                    OrderItems = new List<OrderItem>()
                };

                foreach (var item in cart)
                {
                    var product = _context.Products
                        .First(p => p.Id == item.ProductId);

                    order.OrderItems.Add(new OrderItem
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        Price = item.Price,
                        Quantity = item.Quantity
                    });

                    product.Stock -= item.Quantity;
                }

                _context.Orders.Add(order);
                _context.SaveChanges();

                transaction.Commit();

                HttpContext.Session.Remove("ShoppingCart");

                TempData["Success"] =
                    "Your order has been placed successfully!";

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                transaction.Rollback();

                ModelState.AddModelError("",
                    "Something went wrong while placing your order.");

                return View("Index", model);
            }
        }
    }
}
