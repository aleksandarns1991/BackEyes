using BackEyes.Models;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;

namespace BackEyes.Services
{
    public class MailService : IMailService
    {
        public async Task SendAsync(Mail mail, string description)
        {
            try
            {
                using var client = new SmtpClient(mail.Hostname, mail.Port)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(mail.Sender, mail.AuthCode)
                };

                using var message = new MailMessage
                {
                    From = new MailAddress(mail.Sender!),
                    Subject = mail.Subject,
                    Body = $"{mail.Body}{Environment.NewLine}{description}",
                    IsBodyHtml = false
                };

                foreach(var item in mail.Receivers)
                {
                    message.To.Add(item);
                }

                if (!string.IsNullOrEmpty(mail.AttachmentPath))
                {
                    message.Attachments.Add(new Attachment(mail.AttachmentPath));
                }

                await client.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Sending mail error: {ex.Message}");
            }
        }
    }
}
