using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.ViewModels;

namespace WebApplication2.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            IEnumerable<Product> products = await _context.Products
                .Include(m => m.ProductImages)
                .Include(m => m.Category)
                //.Take(4)
                .Where(m=> !m.IsDeleted).ToListAsync();

            IEnumerable<Category> categories = await _context.Categories
                .Include(m => m.Products)
                .Where(m => !m.IsDeleted)
                .ToListAsync();

            HomeVM homeVM = new()
            {
                Products = products,
                Categories = categories
               
            };
            return View(homeVM);
        }

        public async Task<IActionResult> Search(string? searchtext)
        {
            IEnumerable<Product> products = await _context.Products
                .Include(m => m.ProductImages)
                .Include(m => m.Category)
                .Where(m => !m.IsDeleted && m.Name.Contains(searchtext) || searchtext==null)
                .ToListAsync();

            HomeVM homeVM = new()
            {
                Products = products
            };
            return PartialView("_ProductPartial", homeVM);
        }

        public async Task<IActionResult> CategoryFilter(int categoryId)
        {
            IEnumerable<Product> products = await _context.Products
               .Include(m => m.ProductImages)
               .Include(m => m.Category)
               .Where(m => !m.IsDeleted && m.CategoryId == categoryId)
               .ToListAsync();

            HomeVM homeVM = new()
            {
                Products = products
            };
            return PartialView("_ProductPartial", homeVM);
        }


        public async Task<IActionResult> Sorting(string sortingType)
        {
            IEnumerable<Product> products = await _context.Products
               .Include(m => m.ProductImages)
               .Include(m => m.Category)
               .Where(m => !m.IsDeleted )
               .ToListAsync();
            switch (sortingType)
            {
                case "lowToHigh":
                products = products.OrderBy(m => m.Price);
                    break;

                case "highToLow":
                    products = products.OrderByDescending(m => m.Price);
                    break;

                case "AZ":
                    products = products.OrderBy(m => m.Name);
                    break;

                case "ZA":
                    products = products.OrderByDescending(m => m.Name);
                    break;

                    default:
                 
                    break;

            }
            HomeVM homeVM = new()
            {
                Products = products
            };
            return PartialView("_ProductPartial", homeVM);
        }

        public async Task<IActionResult> PriceFilter(decimal maxPrice)
        {
            IEnumerable<Product> products = await _context.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Where(p => !p.IsDeleted && p.Price <= maxPrice)
                .ToListAsync();

            HomeVM homeVM = new()
            {
                Products = products
            };

            return PartialView("_ProductPartial", homeVM);
        }

    }
}
