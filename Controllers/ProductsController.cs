
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AMTechElectronics.Data;

namespace AMTechElectronics.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }
    }
}
