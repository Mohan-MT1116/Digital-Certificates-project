using DigitalCertificates.Data;
using DigitalCertificates.Models;
using DigitalCertificates.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

//namespace DigitalCertificates.Controllers
namespace DigitalCertificates.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICertificateService _certificateService;

        public AdminController(AppDbContext context,UserManager<ApplicationUser> userManager, ICertificateService certificateService)
        {
            _context = context;
            _userManager = userManager;
            _certificateService = certificateService;
        }

        // ---------------- CERTIFICATE REQUESTS ----------------

        public async Task<IActionResult> Requests()
        {
            var requests = await _context.CertificateRequests
                .Include(r => r.User)
                .Include(r => r.CertificateTemplate)
                 .Where(r => r.Status == "Pending")
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Approve(int id)
        {
            var req = await _context.CertificateRequests
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (req == null)
                return NotFound();

            req.Status = "Approved";
            req.ApprovedDate = DateTime.Now;   // add this property

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Requests));
        }

        public async Task<IActionResult> Reject(int id)
        {
            var req = await _context.CertificateRequests.FindAsync(id);

            if (req == null)
                return NotFound();

            req.Status = "Rejected";
            await _context.SaveChangesAsync();

            return RedirectToAction("Requests");
        }

        // ---------------- USER MANAGEMENT ----------------

        // Show Pending Users
        public async Task<IActionResult> PendingUsers()
        {
            var users = await _userManager.Users
                        .Where(u => !u.IsApproved)
                        .ToListAsync();

            return View(users);
        }

        // Approve User
        [HttpPost]
        public async Task<IActionResult> ApproveUser(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
                return NotFound();

            user.IsApproved = true;
            await _userManager.UpdateAsync(user);

            return RedirectToAction("PendingUsers");
        }
        public async Task<IActionResult> GenerateCertificate(int id)
        {
            var request = await _context.CertificateRequests
                .Include(r => r.User)
                .Include(r => r.CertificateTemplate)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound();

            var pdfBytes = await _certificateService.GenerateCertificatePdfOnlyAsync(id);
            return File(pdfBytes, "application/pdf", "Certificate.pdf");
        }
        public IActionResult Dashboard()
        {
            ViewBag.PendingUsers = _userManager.Users.Count(u => !u.IsApproved);
            ViewBag.PendingRequests = _context.CertificateRequests.Count(r => r.Status == "Pending");
            ViewBag.ApprovedRequests = _context.CertificateRequests.Count(r => r.Status == "Approved");

            return View();
        }
    }
}