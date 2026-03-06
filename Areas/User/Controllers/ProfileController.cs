using DigitalCertificates.Data;
using DigitalCertificates.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DigitalCertificates.Areas.User.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);

            var profileExists = _context.UserProfiles.Any(x => x.UserId == user.Id);
            if (profileExists)
                return RedirectToAction("Details");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserProfile profile)
        {
            var user = await _userManager.GetUserAsync(User);

            profile.UserId = user.Id;
            _context.UserProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details");
        }

        public async Task<IActionResult> Details()
        {
            var user = await _userManager.GetUserAsync(User);
            var profile = _context.UserProfiles.FirstOrDefault(x => x.UserId == user.Id);

            return View(profile);
        }
    }

}
