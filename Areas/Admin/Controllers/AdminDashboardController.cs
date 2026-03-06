using DigitalCertificates.Data;
using DigitalCertificates.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DigitalCertificates.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public AdminDashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new AdminDashboardVM
            {
                TotalUsers = _context.Users.Count(),
                TotalRequests = _context.CertificateRequests.Count(),
                PendingRequests = _context.CertificateRequests.Count(x => x.Status == "Pending")
            };

            return View(model);
        }

    }
}
