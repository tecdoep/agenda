using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace Agenda.Infrastructure.Services;

public class EmailService(IConfiguration configuration, ILogger<EmailService> logger) : IEmailService
{
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<EmailService> _logger = logger;
    public async Task SendEmailAsync(EmailMessage message)
    {
        try
        {
            var smtpHost = _configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
            var smtpUser = _configuration["Email:SmtpUser"] ?? throw new InvalidOperationException("Email:SmtpUser no configurado");
            var smtpPassword = _configuration["Email:SmtpPassword"] ?? throw new InvalidOperationException("Email:SmtpPassword no configurado");
            var fromEmail = _configuration["Email:FromEmail"] ?? smtpUser;
            var fromName = _configuration["Email:FromName"] ?? "Agenda Sistema";

            using var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPassword),
                EnableSsl = true,
                Timeout = 30000 // 30 segundos
            };

            using var mailMessage = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName),
                Subject = message.Subject,
                Body = message.Body,
                IsBodyHtml = message.IsHtml
            };

            if (message.Attachments?.Count > 0)
            {
                foreach (var attachment in message.Attachments)
                {
                    var ms = new MemoryStream(attachment.Content);
                    mailMessage.Attachments.Add(new Attachment(ms, attachment.FileName, attachment.ContentType));
                }
            }

            foreach (var to in message.To)
            {
                if (!string.IsNullOrWhiteSpace(to))
                {
                    mailMessage.To.Add(to);
                }
            }

            if (mailMessage.To.Count == 0)
            {
                _logger.LogWarning("No hay destinatarios válidos para el correo: {Subject}", message.Subject);
                return;
            }

            await smtpClient.SendMailAsync(mailMessage);

            _logger.LogInformation("Correo enviado exitosamente a {Count} destinatarios. Asunto: {Subject}",
                mailMessage.To.Count, message.Subject);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al enviar correo. Asunto: {Subject}, Destinatarios: {To}",
                message.Subject, string.Join(", ", message.To));
            throw;
        }
    }
}
