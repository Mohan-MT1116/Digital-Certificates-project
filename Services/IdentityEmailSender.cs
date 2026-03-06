using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

namespace DigitalCertificates.Services
{
    public class IdentityEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // TEMP: log link instead of real email
            Console.WriteLine("=================================");
            Console.WriteLine($"TO: {email}");
            Console.WriteLine($"SUBJECT: {subject}");
            Console.WriteLine(htmlMessage);
            Console.WriteLine("=================================");

            return Task.CompletedTask;
        }
    }
}
