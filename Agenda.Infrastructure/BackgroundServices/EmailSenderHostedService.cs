using Agenda.Core.Interfaces.Service;
using Agenda.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.BackgroundServices;

/// <summary>
/// Servicio en segundo plano que procesa la cola de correos electrónicos
/// </summary>
public class EmailSenderHostedService(
    ILogger<EmailSenderHostedService> logger,
    BackgroundEmailService backgroundEmailService,
    IServiceProvider serviceProvider) : BackgroundService
{
    private readonly ILogger<EmailSenderHostedService> _logger = logger;
    private readonly BackgroundEmailService _backgroundEmailService = backgroundEmailService;
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("EmailSenderHostedService iniciado");

        var reader = _backgroundEmailService.GetQueueReader();

        try
        {
            // Procesa continuamente los mensajes de la cola
            await foreach (var emailMessage in reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    // Crear un scope para resolver servicios Scoped
                    using var scope = _serviceProvider.CreateScope();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    _logger.LogInformation("Procesando correo: {Subject}", emailMessage.Subject);

                    await emailService.SendEmailAsync(emailMessage);

                    _logger.LogInformation("Correo procesado exitosamente: {Subject}", emailMessage.Subject);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al procesar correo: {Subject}", emailMessage.Subject);
                }

                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("EmailSenderHostedService está deteniéndose");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crítico en EmailSenderHostedService");
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("EmailSenderHostedService detenido");
        await base.StopAsync(cancellationToken);
    }
}
