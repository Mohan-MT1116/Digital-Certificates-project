using DigitalCertificates.Data;
using DigitalCertificates.Models;
using DigitalCertificates.Services;
using Microsoft.EntityFrameworkCore;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Cryptography;
using System.Text;

public class CertificateService : ICertificateService
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public CertificateService(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // ✅ MAIN METHOD (Required by Interface)
    public async Task<string> GenerateCertificateAsync(int requestId)
    {
        var request = await _context.CertificateRequests
            .Include(r => r.User)
            .Include(r => r.CertificateTemplate)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            throw new Exception("Certificate request not found.");

        if (request.Status == "Approved")
            throw new Exception("Certificate already generated.");

        var user = request.User;
        var template = request.CertificateTemplate;

        var folderPath = Path.Combine(_env.WebRootPath, "certificates");

        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);

        var fileName = $"CERT-{Guid.NewGuid()}.pdf";
        var fullPath = Path.Combine(folderPath, fileName);

        var rawData = $"{request.Id}-{user.UserName}-{DateTime.UtcNow}";
        var hash = GenerateCertificateHash(rawData);

        request.CertificateHash = hash;

        var verifyUrl = $"https://yourdomain.com/verify/{request.Id}?hash={Uri.EscapeDataString(hash)}";
        var qrBytes = GenerateQrCode(verifyUrl);

        GeneratePdf(fullPath, user, template, qrBytes);

        request.CertificatePath = "/certificates/" + fileName;
        request.Status = "Approved";
        request.ApprovedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return request.CertificatePath;
    }

    // ✅ ADMIN PREVIEW / DOWNLOAD ONLY
    public async Task<byte[]> GenerateCertificatePdfOnlyAsync(int requestId)
    {
        var request = await _context.CertificateRequests
            .Include(r => r.User)
            .Include(r => r.CertificateTemplate)
            .FirstOrDefaultAsync(r => r.Id == requestId);

        if (request == null)
            throw new Exception("Certificate request not found.");

        var user = request.User;
        var template = request.CertificateTemplate;

        var rawData = $"{request.Id}-{user.UserName}-{DateTime.UtcNow}";
        var hash = GenerateCertificateHash(rawData);

        var verifyUrl = $"https://yourdomain.com/verify/{request.Id}?hash={Uri.EscapeDataString(hash)}";
        var qrBytes = GenerateQrCode(verifyUrl);

        using var stream = new MemoryStream();

        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0);

                page.Background()
                    .Image(template.BackgroundImagePath)
                    .FitArea();

                page.Content().Element(e =>
                {
                    e.PaddingLeft(template.TextPositionX ?? 0)
                     .PaddingTop(template.TextPositionY ?? 0)
                     .Text(user.UserName)
                     .FontSize(template.FontSize ?? 20)
                     .Bold();
                });

                // ✅ FIXED QR POSITION
                page.Content().Element(e =>
                {
                    e.PaddingLeft(template.QrPositionX ?? 0)
                     .PaddingTop(template.QrPositionY ?? 0)
                     .Width(template.QrSize ?? 100)
                     .Height(template.QrSize ?? 100)
                     .Image(qrBytes);
                });
            });
        }).GeneratePdf(stream);

        return stream.ToArray();
    }

    private byte[] GenerateQrCode(string url)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrData);
        return qrCode.GetGraphic(20);
    }

    private string GenerateCertificateHash(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes);
    }

    private void GeneratePdf(string path, ApplicationUser user, CertificateTemplate template, byte[] qrBytes)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(0);

                page.Background()
                    .Image(template.BackgroundImagePath)
                    .FitArea();

                page.Content().Element(e =>
                {
                    e.PaddingLeft(template.TextPositionX ?? 0)
                     .PaddingTop(template.TextPositionY ?? 0)
                     .Text(user.UserName)
                     .FontSize(template.FontSize ?? 20)
                     .Bold();
                });

                // ✅ FIXED QR POSITION HERE ALSO
                page.Content().Element(e =>
                {
                    e.PaddingLeft(template.QrPositionX ?? 0)
                     .PaddingTop(template.QrPositionY ?? 0)
                     .Width(template.QrSize ?? 100)
                     .Height(template.QrSize ?? 100)
                     .Image(qrBytes);
                });
            });
        }).GeneratePdf(path);
    }
}