namespace Assignment.Areas.Identity.Pages.Account.Manage
{
    using System.Net;
    using System.Net.Mail;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Identity.UI.Services;

    public class EmailSender : IEmailSender
    {
        private readonly string _emailFrom;
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;

        public EmailSender()
        {
            _emailFrom = "your-email@example.com";
            _smtpServer = "smtp.gmail.com";
            _smtpPort = 587;
            _smtpUsername = "your-email@example.com";
            _smtpPassword = "YOUR_GMAIL_APP_PASSWORD";
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var message = new MailMessage(_emailFrom, email, subject, htmlMessage)
            {
                IsBodyHtml = true
            };

            using (var client = new SmtpClient(_smtpServer, _smtpPort))
            {
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(_smtpUsername, _smtpPassword);
                client.EnableSsl = true;
                try
                {
                    await client.SendMailAsync(message);
                }
                catch (Exception ex)
                {
                    // Log the exception or rethrow it.
                    throw;
                }
            }
        }
    }
}

