using AMTechElectronics.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("Admin/Orders")]
    public class AdminOrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminOrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View All Orders
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return View("/Views/Admin/Orders/Index.cshtml", orders);
        }

        // View Order Details
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound();

            return View("/Views/Admin/Orders/Details.cshtml", order);
        }

        // Update Order Status
        [HttpPost("UpdateStatus/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            if (!allowedStatuses.Contains(status))
                return BadRequest("Invalid order status.");

            using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var order = await _context.Orders
                    .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(o => o.OrderId == id);

                if (order == null)
                    return NotFound();

                if (order.OrderStatus == "Cancelled" &&
                    status != "Cancelled")
                {
                    TempData["Error"] =
                        "A cancelled order cannot be reactivated.";

                    return RedirectToAction(nameof(Index));
                }

                // Restore stock when an order is cancelled
                if (status == "Cancelled" &&
                    order.OrderStatus != "Cancelled")
                {
                    foreach (var item in order.OrderItems)
                    {
                        if (item.Product != null)
                        {
                            item.Product.StockQuantity += item.Quantity;
                        }
                    }
                }

                order.OrderStatus = status;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] =
                    "Order status updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaction.RollbackAsync();

                TempData["Error"] =
                    "Unable to update order status.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}