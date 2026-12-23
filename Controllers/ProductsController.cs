
using Microsoft.AspNetCore.Mvc;
using FreshMart.Data;

namespace FreshMart.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(
            string? category,
            string? search,
            string? sortOrder,
            int page = 1)
        {
            int pageSize = 8;

            var products = _context.Products.AsQueryable();

            // Category filtering
            if (!string.IsNullOrWhiteSpace(category))
            {
                products = products.Where(p => p.Category == category);
            }

            // Product search
            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                    p.Name.Contains(search) ||
                    p.Category.Contains(search));
            }

            // Sorting
            switch (sortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "name_asc":
                    products = products.OrderBy(p => p.Name);
                    break;

                default:
                    products = products.OrderBy(p => p.Id);
                    break;
            }

            // Calculate pagination
            int totalProducts = products.Count();

            int totalPages = (int)Math.Ceiling(
                totalProducts / (double)pageSize);

            totalPages = Math.Max(1, totalPages);
            page = Math.Clamp(page, 1, totalPages);

            // Get products for current page
            var pagedProducts = products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Search = search;
            ViewBag.Category = category;
            ViewBag.SortOrder = sortOrder;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(pagedProducts);
        }

        public IActionResult Details(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
