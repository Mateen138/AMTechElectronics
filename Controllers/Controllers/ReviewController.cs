
using System.Security.Claims;
using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers
{
    [Authorize]
    [Route("Review")]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("Create")]
        public async Task<IActionResult> Create(int productId)
        {
            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.ProductName = product.Name;
            ViewBag.ProductId = productId;

            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int productId, int rating, string comment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var product = await _context.Products.FindAsync(productId);

            if (product == null)
            {
                return NotFound();
            }

            if (rating < 1 || rating > 5)
            {
                TempData["Error"] = "Rating must be between 1 and 5.";
                return RedirectToAction("Create", new { productId });
            }

            if (string.IsNullOrWhiteSpace(comment) || comment.Length > 1000)
            {
                TempData["Error"] = "Please enter a comment of up to 1000 characters.";
                return RedirectToAction("Create", new { productId });
            }

            var hasPurchased = await _context.Orders
                .AnyAsync(o => o.UserId == userId
                    && o.OrderStatus != "Cancelled"
                    && o.OrderItems.Any(i => i.ProductId == productId));

            if (!hasPurchased)
            {
                TempData["Error"] = "You can review only products you have ordered.";
                return RedirectToAction("Index", "Home");
            }

            var alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.UserId == userId
                    && r.ProductId == productId);

            if (alreadyReviewed)
            {
                TempData["Error"] = "You have already reviewed this product.";
                return RedirectToAction("Index", "Home");
            }

            var review = new Review
            {
                ProductId = productId,
                UserId = userId!,
                Rating = rating,
                Comment = comment.Trim(),
                ReviewDate = DateTime.Now
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your review was submitted successfully!";

            return RedirectToAction("Index", "Home");
        }
    }
}
