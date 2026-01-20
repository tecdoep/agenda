using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

/// <summary>
/// Servicio para enviar correos electrónicos
/// </summary>
public interface IEmailService
{
    Task SendEmailAsync(EmailMessage message);
}

/// <summary>
/// Servicio para encolar correos que serán enviados en segundo plano
/// </summary>
public interface IBackgroundEmailService
{
    void QueueEmail(EmailMessage message);
}
