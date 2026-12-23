using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using FreshMart.Models;
using FreshMart.Data;

namespace FreshMart.Controllers
{
    
public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }
        private const string CartSessionKey = "ShoppingCart";

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetString(CartSessionKey);

            return cart == null
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(cart)
                    ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString(
                CartSessionKey,
                JsonSerializer.Serialize(cart)
            );
        }

        public IActionResult Index()
        {
            return View(GetCart());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

    
        public IActionResult AddToCart(int productId)
        {
            var product = _context.Products
    .FirstOrDefault(p => p.Id == productId);

            if (product == null)
                return NotFound();

            var cart = GetCart();

            var item = cart.FirstOrDefault(
                p => p.ProductId == productId
            );

            int currentQuantity = item?.Quantity ?? 0;

            if (currentQuantity + 1 > product.Stock)
            {
                TempData["Message"] = "Sorry! Available stock limit reached.";
                return RedirectToAction("Index", "Cart");
            }

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = 1
                });
            }

            SaveCart(cart);

            TempData["Message"] = product.Name + " added to your cart!";

            return RedirectToAction("Index", "Cart");
        }

        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(
                p => p.ProductId == productId
            );

            var product = _context.Products
       .FirstOrDefault(p => p.Id == productId);
            if (item != null && product != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else if (quantity <= product.Stock)
                    item.Quantity = quantity;
                else
                    TempData["Message"] = "Requested quantity exceeds available stock.";
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();

            cart.RemoveAll(p => p.ProductId == productId);

            SaveCart(cart);

            return RedirectToAction("Index");
        }
    }
}
