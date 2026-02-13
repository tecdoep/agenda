using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;
using System.Threading.Channels;

namespace Agenda.Infrastructure.Services;

/// 
/// Servicio para encolar correos que serán procesados en segundo plano
/// 
public class BackgroundEmailService(ILogger<BackgroundEmailService> logger) : IBackgroundEmailService
{
    private readonly ILogger<BackgroundEmailService> _logger = logger;
    private readonly Channel<EmailMessage> _emailQueue = Channel.CreateBounded<EmailMessage>(new BoundedChannelOptions(100)
    {
        FullMode = BoundedChannelFullMode.Wait
    }
    );

    public void QueueEmail(EmailMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);        
        var written = _emailQueue.Writer.TryWrite(message);

        if (written)
        {
            _logger.LogInformation("Correo encolado: {Subject} para {Count} destinatarios",
                message.Subject, message.To.Length);
        }
        else
        {
            _logger.LogWarning("No se pudo encolar el correo: {Subject}. La cola está llena.", message.Subject);
        }
    }

    public ChannelReader<EmailMessage> GetQueueReader()
    {
        return _emailQueue.Reader;
    }
}
