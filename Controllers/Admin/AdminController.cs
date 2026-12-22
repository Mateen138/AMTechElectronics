
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AMTechElectronics.Data;

namespace AMTechElectronics.Controllers.Admin
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            // Basic Statistics
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalCustomers = await _context.Users.CountAsync();

            // Order Statistics
            ViewBag.TotalOrders = await _context.Orders.CountAsync();

            ViewBag.PendingOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Pending");

            ViewBag.DeliveredOrders = await _context.Orders
                .CountAsync(o => o.OrderStatus == "Delivered");

            // Total Revenue (excluding cancelled orders)
            ViewBag.TotalRevenue = await _context.Orders
                .Where(o => o.OrderStatus != "Cancelled")
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

            // Five Most Recent Orders
            ViewBag.RecentOrders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .ToListAsync();

            return View();
        }
    }
}
