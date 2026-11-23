using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MailKit;

namespace BTKAkademiAi.WebUI.Services{
    public interface IMailSender{
        Task SendAsync(string toName, string toEmail, string subject, string body);
    }
    public class SmtpMailSender :IMailSender{
        private readonly IConfiguration _configuration;

        public SmtpMailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendAsync(string toName, string toEmail, string subject, string body)
        {
            var section = _configuration.GetSection("Email");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(section["FromName"], section["UserName"]));
            message.To.Add(new MailboxAddress(toName, toEmail));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };

            using var client = new MailKit.Net.Smtp.SmtpClient();
            await client.ConnectAsync(section["SmtpHost"], int.Parse(section["SmtpPort"]!), SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(section["UserName"], section["Password"]);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}