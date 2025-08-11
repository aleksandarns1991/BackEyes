using BackEyes.Models;

namespace BackEyes.Services
{
    public interface IMailService
    {
        Task SendAsync(Mail mail, string description);
    }
}
