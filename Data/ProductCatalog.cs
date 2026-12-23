
using FreshMart.Models;

namespace FreshMart.Data
{
    public static class ProductCatalog
    {
        public static List<Product> Products = new()
        {
            new Product
            {
                Id = 1,
                Name = "Fresh Apples",
                Category = "Fruits",
                Price = 350,
                Stock = 50,
                Description = "Fresh and juicy apples."
            },
            new Product
            {
                Id = 2,
                Name = "Fresh Bananas",
                Category = "Fruits",
                Price = 180,
                Stock = 40,
                Description = "Naturally sweet bananas."
            },
            new Product
            {
                Id = 3,
                Name = "Fresh Milk",
                Category = "Dairy",
                Price = 250,
                Stock = 30,
                Description = "Fresh dairy milk."
            },
            new Product
            {
                Id = 4,
                Name = "Fresh Bread",
                Category = "Bakery",
                Price = 160,
                Stock = 25,
                Description = "Soft and freshly baked bread."
            }
        };
    }
}
