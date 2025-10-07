using System.Net;
using System.Net.Mail;
using ShoapMart.Api.interfaces;

namespace ShopMart.Api.Services
{
    public class EmailService : IEmailRepository
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }


        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = false)
        {
            var smtpHost = _config["Email:SmtpHost"];
            var smtpPort = int.Parse(_config["Email:SmtpPort"]);
            var smtpUser = _config["Email:SmtpUser"];
            var smtpPass = _config["Email:SmtpPass"];

            using var mail = new MailMessage();
            mail.From = new MailAddress(smtpUser, "ShopMart Support");
            mail.To.Add(toEmail);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = isHtml;

            using var smtp = new SmtpClient(smtpHost, smtpPort);
            smtp.Credentials = new NetworkCredential(smtpUser, smtpPass);
            smtp.EnableSsl = true;

            try
            {
                await smtp.SendMailAsync(mail);
                return true;
            }
            catch (Exception)
            {

                return false;
            }
        }
    }
}