using System.Net.Mail;
using System.Text.RegularExpressions;

namespace BackEyes.Models
{
    public class Mail
    {
        public List<string> Receivers { get; set; }
        public string? Sender { get; set; }
        public string? AuthCode { get; set; }
        public string? Hostname { get; set; } 
        public string? Subject { get; set; }
        public string? Body { get; set; }
        public string? AttachmentPath { get; set; }
        public int Port { get; set; }

        public Mail()
        {
            Receivers = new();
        }

        public bool HasValidInput()
        {
            const string smtpRegex = "^smtp(\\.[a-zA-Z0-9-]+)+\\.[a-zA-Z]{2,}$";

            return MailAddress.TryCreate(Sender, out MailAddress? _)
                && Receivers.Any()
                && !string.IsNullOrWhiteSpace(AuthCode)
                && !string.IsNullOrWhiteSpace(Subject)
                && !string.IsNullOrWhiteSpace(Body)
                && Regex.IsMatch(Hostname!, smtpRegex)
                && Port > 0;
        }
    }
}
