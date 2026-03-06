using DigitalCertificates.Data;
using DigitalCertificates.Models;
using DigitalCertificates.Services;
using DigitalCertificates.Data;
using DigitalCertificates.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 🔹 DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Identity
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// ✅ ADDED: Correct Identity cookie paths (FIXES AccessDenied 404)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// 🔹 REQUIRED for Register/Login (fixes crash)
builder.Services.AddScoped<IEmailSender, IdentityEmailSender>();


// 🔹 MVC + Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICertificateService, CertificateService>();
builder.Services.AddRazorPages();

var app = builder.Build();

// ---------------- MIDDLEWARE ----------------

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// 🔹 Seed Roles & Admin (unchanged)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await DbInitializer.SeedRolesAndAdminAsync(services);
}

// ---------------- ROUTING ----------------

// 🔹 Area routing (Admin)
// Area routing
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Default route (User area default)
app.MapControllerRoute(
    name: "default",
    pattern: "{area=User}/{controller=Home}/{action=Index}/{id?}");

// 🔹 REQUIRED for Identity UI (Register/Login/Logout)
app.MapRazorPages();

app.Run();
