using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers
{
    [Authorize]
    [Route("Checkout")]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Checkout
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Your shopping cart is empty.";
                return RedirectToAction("Index", "Cart");
            }

            foreach (var item in cart.CartItems)
            {
                if (item.Product == null ||
                    !item.Product.IsAvailable ||
                    item.Product.StockQuantity < item.Quantity)
                {
                    TempData["Error"] =
                        "Some products are unavailable or have insufficient stock.";
                    return RedirectToAction("Index", "Cart");
                }
            }

           ViewBag.Addresses = await _context.Addresses
    .Where(a => a.UserId == userId)
    .ToListAsync();

return View(cart);
        }

        // POST: Place Order
        
[HttpPost("PlaceOrder")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> PlaceOrder(int addressId)
{
    var userId = _userManager.GetUserId(User);

    // Find the selected address belonging to this customer
    var address = await _context.Addresses
        .FirstOrDefaultAsync(a =>
            a.AddressId == addressId &&
            a.UserId == userId);

    if (address == null)
    {
        TempData["Error"] = "Please select a valid delivery address.";
        return RedirectToAction(nameof(Index));
    }

    var cart = await _context.Carts
        .Include(c => c.CartItems)
        .ThenInclude(i => i.Product)
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (cart == null || !cart.CartItems.Any())
    {
        TempData["Error"] = "Your shopping cart is empty.";
        return RedirectToAction("Index", "Cart");
    }

    foreach (var item in cart.CartItems)
    {
        if (item.Product == null ||
            !item.Product.IsAvailable ||
            item.Quantity < 1 ||
            item.Product.StockQuantity < item.Quantity)
        {
            TempData["Error"] =
                "A product is unavailable or has insufficient stock.";

            return RedirectToAction("Index", "Cart");
        }
    }

    using var transaction =
        await _context.Database.BeginTransactionAsync();

    try
    {
        var order = new Order
        {
            UserId = userId!,
            OrderDate = DateTime.Now,
            PaymentMethod = "Cash on Delivery",
            OrderStatus = "Pending",

            TotalAmount = cart.CartItems.Sum(
                i => i.Product!.Price * i.Quantity),

            // Save delivery address in the order
            DeliveryFullName = address.FullName,
            DeliveryPhoneNumber = address.PhoneNumber,
            DeliveryStreetAddress = address.StreetAddress,
            DeliveryCity = address.City,
            DeliveryState = address.State,
            DeliveryPostalCode = address.PostalCode,
            DeliveryCountry = address.Country
        };

        _context.Orders.Add(order);

        foreach (var item in cart.CartItems)
        {
            var orderItem = new OrderItem
            {
                Order = order,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.Product!.Price
            };

            _context.OrderItems.Add(orderItem);

            item.Product.StockQuantity -= item.Quantity;
        }

        _context.CartItems.RemoveRange(cart.CartItems);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return RedirectToAction(
            nameof(Success),
            new { id = order.OrderId });
    }
    catch
    {
        await transaction.RollbackAsync();

        TempData["Error"] =
            "Something went wrong while placing your order.";

        return RedirectToAction(nameof(Index));
    }
}


        // GET: Order Success
        [HttpGet("Success/{id}")]
        public async Task<IActionResult> Success(int id)
        {
            var userId = _userManager.GetUserId(User);

            var order = await _context.Orders
                .FirstOrDefaultAsync(o =>
                    o.OrderId == id && o.UserId == userId);

            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}