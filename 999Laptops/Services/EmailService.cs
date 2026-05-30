using System.Net;
using System.Net.Mail;
using LaptopEcommerceAndMore.Interfaces;

namespace LaptopEcommerceAndMore.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string message)
        {
            var server = _config["SmtpSettings:Server"];
            var port = int.Parse(_config["SmtpSettings:Port"] ?? "25");
            var user = _config["SmtpSettings:Username"];
            var pass = _config["SmtpSettings:Password"];

            using (var client = new SmtpClient(server, port))
            {
                if (string.IsNullOrWhiteSpace(user))
                {
                    client.UseDefaultCredentials = true;
                }
                else
                {
                    client.Credentials = new NetworkCredential(user, pass);
                }

                client.EnableSsl = false;

                var fromAddress = string.IsNullOrWhiteSpace(user) ? "no-reply@localhost" : user;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromAddress, "999 Laptops Shop"),
                    Subject = subject,
                    Body = message,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(email);

                await client.SendMailAsync(mailMessage);
            }
        }
    }
}