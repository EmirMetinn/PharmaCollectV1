using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using System;

namespace PharmaCollectV1.Infrastructure.Services
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        public EmailSender(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var smtpHost = _configuration["Email:Smtp:Host"];
            var portString = _configuration["Email:Smtp:Port"];
            if (string.IsNullOrEmpty(portString))
                throw new Exception("SMTP port ayarı bulunamadı. Lütfen appsettings.json dosyanızı kontrol edin.");
            var smtpPort = int.Parse(portString);
            var smtpUser = _configuration["Email:Smtp:Username"];
            var smtpPass = _configuration["Email:Smtp:Password"];
            var from = _configuration["Email:Smtp:From"] ?? smtpUser;

            var mail = new MailMessage();
            mail.From = new MailAddress(from);
            mail.To.Add(email);
            mail.Subject = subject;
            mail.Body = htmlMessage;
            mail.IsBodyHtml = true;

            using (var smtp = new SmtpClient(smtpHost, smtpPort))
            {
                smtp.Credentials = new NetworkCredential(smtpUser, smtpPass);
                smtp.EnableSsl = true;
                await smtp.SendMailAsync(mail);
            }
        }
    }
} 