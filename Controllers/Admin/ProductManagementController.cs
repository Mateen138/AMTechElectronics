
using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Products")]
    public class ProductManagementController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductManagementController(
    ApplicationDbContext context,
    IWebHostEnvironment environment)
{
    _context = context;
    _environment = environment;
}

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products
                                .ToListAsync();

            return View("~/Views/Admin/Products/Index.cshtml", products);
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "CategoryId",
                "Name");

            return View("~/Views/Admin/Products/Create.cshtml");
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(
                    await _context.Categories.ToListAsync(),
                    "CategoryId",
                    "Name",
                    product.CategoryId);

                return View("~/Views/Admin/Products/Create.cshtml", product);
                
            }

             product.ImageUrl = await UploadImage(product.ImageFile);   
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
            
        }

        // GET: Edit Product
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "CategoryId",
                "Name",
                product.CategoryId);

            return View("~/Views/Admin/Products/Edit.cshtml", product);
        }

        // POST: Edit Product
        [HttpPost("Edit/{id}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, Product product)
{
    if (id != product.ProductId)
    {
        return NotFound();
    }

    var existingProduct = await _context.Products.FindAsync(id);

    if (existingProduct == null)
    {
        return NotFound();
    }

    if (!ModelState.IsValid)
    {
        ViewBag.Categories = new SelectList(
            await _context.Categories.ToListAsync(),
            "CategoryId",
            "Name",
            product.CategoryId);

        return View("~/Views/Admin/Products/Edit.cshtml", product);
    }

    // Update product details
    existingProduct.Name = product.Name;
    existingProduct.Description = product.Description;
    existingProduct.Price = product.Price;
    existingProduct.StockQuantity = product.StockQuantity;
    existingProduct.CategoryId = product.CategoryId;
    existingProduct.IsAvailable = product.IsAvailable;

    // Upload new image if selected
    if (product.ImageFile != null && product.ImageFile.Length > 0)
    {
        existingProduct.ImageUrl = await UploadImage(product.ImageFile);
    }

    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

// POST: Delete Product
[HttpPost("Delete/{id}")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Delete(int id)
{
    Console.WriteLine("DELETE ACTION WAS REACHED!");
    var product = await _context.Products.FindAsync(id);

    if (product == null)
    {
        return NotFound();
    }

    _context.Products.Remove(product);
    await _context.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}

private async Task<string?> UploadImage(IFormFile? imageFile)
{
    if (imageFile == null || imageFile.Length == 0)
    {
        return null;
    }

    string uploadsFolder = Path.Combine(
        _environment.WebRootPath,
        "images");

    Directory.CreateDirectory(uploadsFolder);

    string uniqueFileName = Guid.NewGuid().ToString()
        + Path.GetExtension(imageFile.FileName);

    string filePath = Path.Combine(
        uploadsFolder,
        uniqueFileName);

    using (var fileStream = new FileStream(filePath, FileMode.Create))
    {
        await imageFile.CopyToAsync(fileStream);
    }

    return "/images/" + uniqueFileName;
}
    }
    
}
