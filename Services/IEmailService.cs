using System.Threading.Tasks;

namespace SalarioPlus.Services
{
    public interface IEmailService
    {
        Task SendAsync(string toEmail, string subject, string htmlBody);
    }
}
