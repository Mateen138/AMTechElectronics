
using System.Diagnostics;
using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? search,
            int? categoryId,
            string? sort)
        {
           var products = _context.Products
    .Include(p => p.Category)
    .Include(p => p.Reviews)
    .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                products = products.Where(p =>
                    p.Name.Contains(search));
            }

            if (categoryId.HasValue)
            {
                products = products.Where(p =>
                    p.CategoryId == categoryId.Value);
            }

            switch (sort)
            {
                case "priceLow":
                    products = products.OrderBy(p => p.Price);
                    break;

                case "priceHigh":
                    products = products.OrderByDescending(p => p.Price);
                    break;

                case "name":
                    products = products.OrderBy(p => p.Name);
                    break;

                default:
                    products = products.OrderBy(p => p.Name);
                    break;
            }

            ViewBag.Categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.Sort = sort;

           var productList = await products.ToListAsync();

return View(productList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
