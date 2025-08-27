using Assignment2.ECommerceAdvancedRouting.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Assignment2.ECommerceAdvancedRouting.Controllers
{
    public class ProductsController : Controller
    {
        // Simulated data source (replace with DB in real app)
        private static readonly List<Product> Products = new()
        {
            new Product { Id = 1, Category = "electronics", Name = "Smartphone", Price = 299.99m, Description = "Latest model smartphone." },
            new Product { Id = 2, Category = "books", Name = "C# Programming", Price = 39.99m, Description = "Learn C# programming." },
            new Product { Id = 3, Category = "clothing", Name = "T-Shirt", Price = 19.99m, Description = "Comfortable cotton T-Shirt." }
        };

public IActionResult Details(string category, int id)
{
    if (string.IsNullOrEmpty(category))
    {
        return BadRequest("Category is required.");
    }

    var product = Products.FirstOrDefault(p => p.Category == category.ToLower() && p.Id == id);
    if (product == null)
    {
        return NotFound();
    }

    return View(product);
}


        public IActionResult Filter(string category, string priceRange)
        {
            if (!TryParsePriceRange(priceRange, out decimal minPrice, out decimal maxPrice))
            {
                return BadRequest("Invalid price range.");
            }

            var filtered = Products.Where(p =>
                p.Category == category.ToLower() &&
                p.Price >= minPrice && p.Price <= maxPrice).ToList();

            ViewBag.Category = category;
            ViewBag.PriceRange = priceRange;

            return View(filtered);
        }

        private bool TryParsePriceRange(string priceRange, out decimal min, out decimal max)
        {
            min = 0; max = decimal.MaxValue;
            var parts = priceRange.Split('-');
            if (parts.Length != 2) return false;

            bool minParsed = decimal.TryParse(parts[0], out min);
            bool maxParsed = decimal.TryParse(parts[1], out max);
            return minParsed && maxParsed && min <= max;
        }
        
        
    }
}
