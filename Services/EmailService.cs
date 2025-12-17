using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace SalarioPlus.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtp;

        public EmailService(IOptions<SmtpSettings> smtpOptions)
        {
            _smtp = smtpOptions.Value;
        }

        public async Task SendAsync(string toEmail, string subject, string htmlBody)
        {
            using var message = new MailMessage();
            message.From = new MailAddress(_smtp.User, "SalarioPlus");
            message.To.Add(toEmail);
            message.Subject = subject;
            message.Body = htmlBody;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(_smtp.Host, _smtp.Port);
            client.EnableSsl = _smtp.EnableSsl;
            client.Credentials = new NetworkCredential(_smtp.User, _smtp.Pass);

            await client.SendMailAsync(message);
        }
    }
}
