using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalCertificates.Data;

namespace DigitalCertificates.Areas.Verification.Controllers
{
   

    public class VerificationController : Controller
    {
        private readonly AppDbContext _context;

        public VerificationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("verify/{id}")]
        public async Task<IActionResult> Verify(int id, string hash)
        {
            var cert = await _context.CertificateRequests
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cert == null || cert.CertificateHash != hash)
                return View("Invalid");

            return View("Valid", cert);
        }
    }
}
