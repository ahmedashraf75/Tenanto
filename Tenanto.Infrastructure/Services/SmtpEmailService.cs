using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tenanto.Application.Common.Interfaces;

namespace Tenanto.Infrastructure.Services
{
    /// <summary>
    /// Sends emails using System.Net.Mail (SMTP).
    /// Reads configuration from the "SmtpSettings" section in appsettings.json.
    ///
    /// TODO [SMTP SETUP REQUIRED]:
    /// ─────────────────────────────────────────────────────────────────────
    /// The current appsettings.json contains placeholder values.
    /// Before this service can actually send emails, you must:
    ///
    /// 1. Replace the SmtpSettings values in appsettings.json with real ones:
    ///    - For Gmail: Host = "smtp.gmail.com", Port = 587, EnableSsl = true
    ///      and use an App Password (not your Gmail password).
    ///    - For Outlook: Host = "smtp-mail.outlook.com", Port = 587, EnableSsl = true
    ///    - For a service like SendGrid: Host = "smtp.sendgrid.net", Port = 587
    ///
    /// 2. Set SenderEmail to the email address you want to send from.
    /// 3. Set Username and Password to valid SMTP credentials.
    ///
    /// Until then, the OTP will be logged to the console (see fallback below).
    /// ─────────────────────────────────────────────────────────────────────
    /// </summary>
    public class SmtpEmailService : IEmailService
    {
        private readonly SmtpSettings _settings;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IOptions<SmtpSettings> settings, ILogger<SmtpEmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            // ── Guard: If SMTP is not configured, log the email content instead ──
            if (string.IsNullOrWhiteSpace(_settings.Host) || _settings.Host == "smtp.example.com")
            {
                _logger.LogWarning(
                    "═══════════════════════════════════════════════════════");
                _logger.LogWarning(
                    "  SMTP NOT CONFIGURED — Email logged to console instead");
                _logger.LogWarning(
                    "  To: {ToEmail}", toEmail);
                _logger.LogWarning(
                    "  Subject: {Subject}", subject);
                _logger.LogWarning(
                    "  Body: {Body}", body);
                _logger.LogWarning(
                    "═══════════════════════════════════════════════════════");
                return;
            }

            // ── Build and send the email via SMTP ──
            using var message = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };
            message.To.Add(toEmail);

            using var client = new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = _settings.EnableSsl
            };

            await client.SendMailAsync(message);

            _logger.LogInformation("Email sent successfully to {ToEmail}", toEmail);
        }
    }
}
