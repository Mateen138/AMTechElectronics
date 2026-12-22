using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Categories")]
    public class CategoryManagementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryManagementController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View All Categories
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories.ToListAsync();

            return View("~/Views/Admin/Categories/Index.cshtml", categories);
        }

        // GET: Create Category
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View("~/Views/Admin/Categories/Create.cshtml");
        }

        // POST: Create Category
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Admin/Categories/Create.cshtml", category);
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // GET: Edit Category
[HttpGet("Edit/{id}")]
public async Task<IActionResult> Edit(int id)

{
    var category = await _context.Categories.FindAsync(id);

    if (category == null)
    {
        return NotFound();
    }

    return View("~/Views/Admin/Categories/Edit.cshtml", category);
    
}
// POST: Edit Category
[HttpPost("Edit/{id}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Category category)
{
    if (id != category.CategoryId)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        return View("~/Views/Admin/Categories/Edit.cshtml", category);
    }

    var existingCategory = await _context.Categories.FindAsync(id);

    if (existingCategory == null)
    {
        return NotFound();
    }

    existingCategory.Name = category.Name;
    existingCategory.Description = category.Description;
    existingCategory.IsActive = category.IsActive;

    await _context.SaveChangesAsync();
    

    return RedirectToAction(nameof(Index));
    
}
// POST: Delete Category
[HttpPost("Delete/{id}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    var category = await _context.Categories.FindAsync(id);

    if (category == null)
    {
        return NotFound();
    }

    bool hasProducts = await _context.Products
        .AnyAsync(p => p.CategoryId == id);

    if (hasProducts)
    {
        TempData["Error"] = "This category cannot be deleted because products are assigned to it.";
        return RedirectToAction(nameof(Index));
    }

    _context.Categories.Remove(category);

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
    }
    
}