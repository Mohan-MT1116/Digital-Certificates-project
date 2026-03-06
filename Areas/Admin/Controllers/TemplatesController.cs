using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DigitalCertificates.Data;
using DigitalCertificates.Models;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;

namespace DigitalCertificates.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class TemplatesController : Controller
    {
        private readonly AppDbContext _context;

        public TemplatesController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public async Task<IActionResult> Index()
        {
            var templates = await _context.CertificateTemplates.ToListAsync();
            return View(templates);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST - supports MULTIPLE template image upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CertificateTemplate model, List<IFormFile> backgroundImages)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (backgroundImages == null || backgroundImages.Count == 0)
            {
                ModelState.AddModelError(string.Empty, "Please upload at least one background image.");
                return View(model);
            }

            string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templateimages");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            foreach (var backgroundImage in backgroundImages)
            {
                if (backgroundImage == null || backgroundImage.Length == 0)
                    continue;

                string fileName = Guid.NewGuid() + Path.GetExtension(backgroundImage.FileName);
                string filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await backgroundImage.CopyToAsync(stream);
                }

                var template = new CertificateTemplate
                {
                    TemplateName = model.TemplateName,
                    Description = model.Description,
                    FontName = model.FontName,
                    FontSize = model.FontSize,
                    TextPositionX = model.TextPositionX,
                    TextPositionY = model.TextPositionY,
                    IsActive = model.IsActive,
                    QrPositionX = model.QrPositionX,
                    QrPositionY = model.QrPositionY,
                    QrSize = model.QrSize,
                    BackgroundImagePath = "/templateimages/" + fileName
                };

                _context.CertificateTemplates.Add(template);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}