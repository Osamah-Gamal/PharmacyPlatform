using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Logging;
using System.IO;
using System.Threading.Tasks;

namespace PharmacySystem.Infrastructure.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly ILogger<EmailSender> _logger;

        public EmailSender(ILogger<EmailSender> logger)
        {
            _logger = logger;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // For development, we log the email and write it to a local file
            var logMessage = $"Email to: {email}\nSubject: {subject}\nMessage: {htmlMessage}\n------------------\n";
            _logger.LogInformation(logMessage);

            // Write to a local directory for testing if needed
            try
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "Emails");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                
                var fileName = $"{System.DateTime.Now:yyyyMMddHHmmss}_{email.Replace("@", "_").Replace(".", "_")}.html";
                await File.WriteAllTextAsync(Path.Combine(path, fileName), htmlMessage);
            }
            catch
            {
                // Ignore file write errors in dev
            }
        }
    }
}
