
using AMTechElectronics.Data;
using AMTechElectronics.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AMTechElectronics.Controllers
{
    [Authorize]
    [Route("Profile")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // View Customer Profile
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var profile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new CustomerProfile
                {
                    UserId = userId ?? string.Empty,
                    FullName = User.Identity?.Name ?? ""
                };
            }

            return View(profile);
        }

        // Save or Update Customer Profile
        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CustomerProfile model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
                return Challenge();

            ModelState.Remove(nameof(CustomerProfile.UserId));

            if (!ModelState.IsValid)
                return View("Index", model);

            var profile = await _context.CustomerProfiles
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new CustomerProfile
                {
                    UserId = userId,
                    FullName = model.FullName,
                    PhoneNumber = model.PhoneNumber
                };

                _context.CustomerProfiles.Add(profile);
            }
            else
            {
                profile.FullName = model.FullName;
                profile.PhoneNumber = model.PhoneNumber;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile saved successfully!";

            return RedirectToAction(nameof(Index));
        }
    }
}

