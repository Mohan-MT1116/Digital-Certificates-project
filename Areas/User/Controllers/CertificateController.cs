using DigitalCertificates.Data;
using DigitalCertificates.Models;
using DigitalCertificates.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO.Compression;

namespace DigitalCertificates.Areas.User.Controllers
{
    [Area("User")]   // ✅ VERY IMPORTANT (prevents 404)
    [Authorize(Roles = "User")]
    public class CertificateController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICertificateService _certificateService;

        public CertificateController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            ICertificateService certificateService)
        {
            _context = context;
            _userManager = userManager;
            _certificateService = certificateService;
        }

        public IActionResult Templates()
        {
            return View(_context.CertificateTemplates.ToList());
        }

        [HttpPost]
        public async Task<IActionResult> Request(int templateId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var request = new CertificateRequest
            {
                UserId = user.Id,
                TemplateId = templateId,
                Status = "Pending",
                RequestedDate = DateTime.Now
            };

            _context.CertificateRequests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyRequests");
        }

        public async Task<IActionResult> MyRequests()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            var requests = await _context.CertificateRequests
                .Where(r => r.UserId == user.Id)
                .Include(r => r.CertificateTemplate)
                .ToListAsync();

            return View(requests);
        }

        public async Task<IActionResult> Preview(int id)
        {
            var template = await _context.CertificateTemplates.FindAsync(id);

            if (template == null)
                return NotFound();

            return View(template);
        }

        // Download a single approved certificate for this user
        public async Task<IActionResult> Download(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var request = await _context.CertificateRequests
                .Include(r => r.CertificateTemplate)
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == user.Id);

            if (request == null || request.Status != "Approved")
                return NotFound();

            var pdfBytes = await _certificateService.GenerateCertificatePdfOnlyAsync(request.Id);
            var fileName = $"{request.CertificateTemplate?.TemplateName ?? "Certificate"}-{request.Id}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        // Download all approved certificates for the current user as a ZIP
        [HttpGet]
        public async Task<IActionResult> DownloadAll()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var approvedRequests = await _context.CertificateRequests
                .Include(r => r.CertificateTemplate)
                .Where(r => r.UserId == user.Id && r.Status == "Approved")
                .ToListAsync();

            if (!approvedRequests.Any())
                return NotFound();

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                foreach (var request in approvedRequests)
                {
                    var entryName = $"{request.CertificateTemplate?.TemplateName ?? "Certificate"}-{request.Id}.pdf";
                    var entry = zip.CreateEntry(entryName, CompressionLevel.Fastest);

                    using var entryStream = entry.Open();
                    var pdfBytes = await _certificateService.GenerateCertificatePdfOnlyAsync(request.Id);
                    await entryStream.WriteAsync(pdfBytes, 0, pdfBytes.Length);
                }
            }

            ms.Position = 0;
            return File(ms.ToArray(), "application/zip", "MyCertificates.zip");
        }
    }
}