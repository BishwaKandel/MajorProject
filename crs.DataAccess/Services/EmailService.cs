using crs.Application.Interfaces;
using crs.Model.DTO;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;
using System.Web;


namespace crs.DataAccess.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration configuration;

        public EmailService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendEmailAsync(
            List<string> to,
            string subject,
            string htmlBody,
            List<string>? cc = null)
        {
            var email = configuration.GetValue<string>("EMAIL_CONFIGURATION:EMAIL");
            var password = configuration.GetValue<string>("EMAIL_CONFIGURATION:PASSWORD");
            var host = configuration.GetValue<string>("EMAIL_CONFIGURATION:HOST");
            var port = configuration.GetValue<int>("EMAIL_CONFIGURATION:PORT");

            using var smtp = new SmtpClient(host, port)
            {
                EnableSsl = true,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(email, password)
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(email!),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            // To
            foreach (var address in to)
            {
                mail.To.Add(address.Trim());
            }

            // CC (optional)
            if (cc != null)
            {
                foreach (var address in cc)
                {
                    mail.CC.Add(address.Trim());
                }
            }

            await smtp.SendMailAsync(mail);
        }

        public async Task SendCollegeQueryEmailAsync(
       CollegeQueryDTO dto,
       string courseName)
        {
            var templatePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "EmailTemplate",
                "CollegeQueryEmail.html");

            string html = await File.ReadAllTextAsync(templatePath);

            html = html.Replace("{{NAME}}", HttpUtility.HtmlEncode(dto.Name))
                       .Replace("{{EMAIL}}", HttpUtility.HtmlEncode(dto.Email))
                       .Replace("{{PHONE}}", HttpUtility.HtmlEncode(dto.Phone ?? "N/A"))
                       .Replace("{{COURSE}}", HttpUtility.HtmlEncode(courseName))
                       .Replace("{{MESSAGE}}", HttpUtility.HtmlEncode(dto.Message ?? "—"));

            var email = configuration.GetValue<string>("EMAIL_CONFIGURATION:EMAIL");
            var password = configuration.GetValue<string>("EMAIL_CONFIGURATION:PASSWORD");
            var host = configuration.GetValue<string>("EMAIL_CONFIGURATION:HOST");
            var port = configuration.GetValue<int>("EMAIL_CONFIGURATION:PORT");

            using var smtp = new SmtpClient(host, port)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(email, password)
            };

            using var mail = new MailMessage
            {
                From = new MailAddress(email!),
                Subject = "New College Information Request",
                Body = html,
                IsBodyHtml = true
            };

            // Fixed receiver
            mail.To.Add("bishwa@yopmail.com");

            await smtp.SendMailAsync(mail);
        }


    }

}
