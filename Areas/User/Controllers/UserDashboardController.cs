using Azure.Core;
using DigitalCertificates.Data;
using DigitalCertificates.Models;
using DigitalCertificates.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace DigitalCertificates.Areas.User.Controllers
{
    [Area("User")]
    [Authorize(Roles = "User")]
    public class UserDashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserDashboardController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        public async Task<IActionResult> User()
        {
            var user = await _userManager.GetUserAsync(HttpContext.User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            // Query only logged-in user's requests
            var requestsQuery = _context.CertificateRequests
                .Include(x => x.CertificateTemplate) // Load Template table
                .Where(x => x.UserId == user.Id);

            var model = new UserDashboardVM
            {
                UserName = user.UserName,

                TotalRequests = await requestsQuery.CountAsync(),
                PendingRequests = await requestsQuery.CountAsync(x => x.Status == "Pending"),
                ApprovedRequests = await requestsQuery.CountAsync(x => x.Status == "Approved"),
                RejectedRequests = await requestsQuery.CountAsync(x => x.Status == "Rejected"),

                RecentRequests = await requestsQuery
                    .OrderByDescending(x => x.RequestedDate)
                    //.Take(5)
                    .ToListAsync()
            };

            // ------------------------------
            // 🔥 PROFILE COMPLETION LOGIC (New Code Added)
            // ------------------------------

            var profile = await _context.UserProfiles
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            int percentage = 0;

            if (profile != null)
            {
                int totalFields = 3;
                int filledFields = 0;

                if (!string.IsNullOrEmpty(profile.FullName)) filledFields++;
                if (!string.IsNullOrEmpty(profile.Email)) filledFields++;
                if (!string.IsNullOrEmpty(profile.Organization)) filledFields++;
                //if (profile.IsApproved) filledFields++;   // ✅ bool check

                //if (profile.CreatedDate != default(DateTime)) filledFields++; // ✅ DateTime check

                percentage = (filledFields * 100) / totalFields;
            }
            else
            {
                percentage = 10; // show minimal bar instead of empty
            }

                model.ProfileCompletionPercentage = percentage;

            // ------------------------------

            return View(model);
        }
       

    }
}
