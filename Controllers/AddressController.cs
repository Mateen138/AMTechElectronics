
using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers
{
    [Authorize]
    [Route("Address")]
    public class AddressController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AddressController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // View All Addresses
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var addresses = await _context.Addresses
                .Where(a => a.UserId == userId)
                .ToListAsync();

            return View(addresses);
        }

        // Add Address Page
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        // Save New Address
        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Address address)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            ModelState.Remove(nameof(Address.UserId));

            if (!ModelState.IsValid)
                return View(address);

            address.UserId = userId;

            if (address.IsDefault)
            {
                var oldAddresses = await _context.Addresses
                    .Where(a => a.UserId == userId)
                    .ToListAsync();

                foreach (var oldAddress in oldAddresses)
                    oldAddress.IsDefault = false;
            }

            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Address added successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Edit Address Page
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == id && a.UserId == userId);

            if (address == null)
                return NotFound();

            return View(address);
        }

        // Update Address
        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Address model)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == id && a.UserId == userId);

            if (address == null)
                return NotFound();

            ModelState.Remove(nameof(Address.UserId));

            if (!ModelState.IsValid)
                return View(model);

            address.FullName = model.FullName;
            address.PhoneNumber = model.PhoneNumber;
            address.StreetAddress = model.StreetAddress;
            address.City = model.City;
            address.State = model.State;
            address.PostalCode = model.PostalCode;
            address.Country = model.Country;

            if (model.IsDefault)
            {
                var otherAddresses = await _context.Addresses
                    .Where(a => a.UserId == userId &&
                                a.AddressId != id)
                    .ToListAsync();

                foreach (var other in otherAddresses)
                    other.IsDefault = false;
            }

            address.IsDefault = model.IsDefault;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Address updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Delete Address
        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a =>
                    a.AddressId == id && a.UserId == userId);

            if (address == null)
                return NotFound();

            _context.Addresses.Remove(address);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Address deleted successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}
