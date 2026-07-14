using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Enums;
using Agenda.Core.Interfaces.Reports;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

/// <summary>
/// Servicio responsable de gestionar todas las notificaciones relacionadas con eventos
/// </summary>
public class EventoNotificationService(
    IBackgroundEmailService backgroundEmailService,
    IDatabaseGestionService dbGestion,
    IReportService reportService,
    ILogger<EventoNotificationService> logger) : IEventoNotificationService
{
    private readonly IBackgroundEmailService _backgroundEmailService = backgroundEmailService;
    private readonly IDatabaseGestionService _dbGestion = dbGestion;
    private readonly IReportService _reportService = reportService;
    private readonly ILogger<EventoNotificationService> _logger = logger;

    public async Task NotificarEventoCreado(int eventoId, Evento evento)
    {
        try
        {
            var correos = await ObtenerCorreosFuncionarios(evento.FuncionariosGestionIds);

            if (correos.Length > 0)
            {
                var emailMessage = new EmailMessage
                {
                    To = correos,
                    Subject = $"Nuevo Evento Creado: {evento.nombre_evento}",
                    Body = GenerarHtmlNotificacionEvento(evento, "creado"),
                    IsHtml = true
                };

                _backgroundEmailService.QueueEmail(emailMessage);
                _logger.LogInformation("Notificación de evento creado encolada. EventoId: {EventoId}, Destinatarios: {Count}",
                    eventoId, correos.Length);
            }
            else
            {
                _logger.LogWarning("No se encontraron correos válidos para notificar el evento creado. EventoId: {EventoId}", eventoId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al encolar notificación de evento creado. EventoId: {EventoId}", eventoId);
        }
    }

    public async Task NotificarEventoActualizado(int eventoId, Evento evento)
    {
        try
        {
            var correos = await ObtenerCorreosFuncionarios(evento.FuncionariosGestionIds);

            if (correos.Length > 0)
            {
                var emailMessage = new EmailMessage
                {
                    To = correos,
                    Subject = $"Evento Actualizado: {evento.nombre_evento}",
                    Body = GenerarHtmlNotificacionEvento(evento, "actualizado"),
                    IsHtml = true
                };

                _backgroundEmailService.QueueEmail(emailMessage);
                _logger.LogInformation("Notificación de evento actualizado encolada. EventoId: {EventoId}, Destinatarios: {Count}",
                    eventoId, correos.Length);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al encolar notificación de evento actualizado. EventoId: {EventoId}", eventoId);
        }
    }

    public async Task NotificarEventoCancelado(int eventoId, Evento evento)
    {
        try
        {
            var correos = await ObtenerCorreosFuncionarios(evento.FuncionariosGestionIds);

            if (correos.Length > 0)
            {
                var emailMessage = new EmailMessage
                {
                    To = correos,
                    Subject = $"Evento Cancelado: {evento.nombre_evento}",
                    Body = GenerarHtmlNotificacionEvento(evento, "cancelado"),
                    IsHtml = true
                };

                _backgroundEmailService.QueueEmail(emailMessage);
                _logger.LogInformation("Notificación de evento cancelado encolada. EventoId: {EventoId}, Destinatarios: {Count}",
                    eventoId, correos.Length);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al encolar notificación de evento cancelado. EventoId: {EventoId}", eventoId);
        }
    }
    public async Task NotificarSeguimientoEvento(int eventoId, Evento evento)
    {
        try
        {
            var correos = await ObtenerCorreosFuncionarios([evento.idFunSeguimiento ?? 0]);

            if (correos.Length > 0)
            {
                var emailMessage = new EmailMessage
                {
                    To = correos,
                    Subject = $"Seguimiento de Evento Asignado: {evento.nombre_evento}",
                    Body = GenerarHtmlNotificacionEvento(evento, "seguimiento"),
                    IsHtml = true
                };

                _backgroundEmailService.QueueEmail(emailMessage);
                _logger.LogInformation("Notificación de seguimiento de evento encolada. EventoId: {EventoId}, Destinatarios: {Count}",
                    eventoId, correos.Length);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al encolar notificación de seguimiento de evento. EventoId: {EventoId}", eventoId);
        }
    }

    public async Task NotificarSeguimientoFinalizado(int eventoId, EventoConSeguimientosDto eventoConSeguimiento, string idUserAuth, CancellationToken ct)
    {
        try
        {
            var correos = await ObtenerCorreosFuncionariosPrincipales();
            if (correos.Length == 0)
            {
                _logger.LogWarning("No se encontraron correos para los funcionarios principales. EventoId: {EventoId}", eventoId);
                return;
            }

            var (content, contentType, fileName) = await _reportService.GenerateReportByEventoIdAsync(eventoConSeguimiento, ReportFormat.Pdf, ct);

            var evento = new Evento()
            {
                nombre_evento = eventoConSeguimiento.NombreEvento,
                lugar = eventoConSeguimiento.Lugar,
                vestimenta = eventoConSeguimiento.NombreVestimenta,
                nombre_contacto = eventoConSeguimiento.NombreContacto,
                tel_contacto = eventoConSeguimiento.TelContacto,
                observaciones = eventoConSeguimiento.Observaciones,
                Instruccion = eventoConSeguimiento.Instruccion
            };

            var emailMessage = new EmailMessage
            {
                To = correos,
                Subject = $"Ficha de seguimiento del evento: {eventoConSeguimiento.NombreEvento} con id: {eventoId}",
                Body = GenerarHtmlNotificacionEvento(evento ?? new Evento(), "seguimiento"),
                IsHtml = true,
                Attachments =
                [
                    new EmailAttachment
                    {
                        FileName = fileName,
                        ContentType = contentType,
                        Content = content
                    }
                ]
            };

            _backgroundEmailService.QueueEmail(emailMessage);
            _logger.LogInformation("Notificación de finalización de seguimiento de evento encolada. EventoId: {EventoId}, Destinatarios: {Count}",
                eventoId, correos.Length);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al encolar notificación de finalización de seguimiento de evento. EventoId: {EventoId}", eventoId);
        }
    }

    /// <summary>
    /// Obtiene los correos electrónicos de los funcionarios asignados
    /// </summary>
    private async Task<string[]> ObtenerCorreosFuncionarios(List<int> funcionarioIds)
    {
        if (funcionarioIds == null || funcionarioIds.Count == 0)
        {
            _logger.LogDebug("No hay funcionarios asignados para obtener correos");
            return [];
        }

        var funcionariosValidados = funcionarioIds
            .Where(id => id > 0)
            .ToList();

        if (funcionariosValidados.Count == 0)
        {
            _logger.LogWarning("No hay funcionarios válidos después de la validación");
            return [];
        }

        try
        {
            var parameters = new Dictionary<string, object>();
            var placeholders = new List<string>();
            for (int i = 0; i < funcionariosValidados.Count; i++)
            {
                var name = $"@idFun{i}";
                parameters[name] = funcionariosValidados[i];
                placeholders.Add(name);
            }

            var query = $@"
                select Correo as Email 
                from C_Funcionarios as cu where cu.idFun IN ({string.Join(",", placeholders)})
                AND cu.Correo IS NOT NULL
                AND cu.Correo != ''
                AND cu.activo = 1";

            var usuarios = await _dbGestion.GetRowsObject<UsuarioEmail>(query, parameters, false);

            var correos = usuarios
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email.Trim())
                .Distinct()
                .ToArray();

            _logger.LogDebug("Se obtuvieron {Count} correos únicos de {TotalFuncionarios} funcionarios",
                correos.Length, funcionariosValidados.Count);

            return correos;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener correos de funcionarios: {FuncionarioIds}",
                string.Join(",", funcionariosValidados));
            return [];
        }
    }
    private async Task<string[]> ObtenerCorreosFuncionariosPrincipales()
    {
        try
        {
            var query = $@"
                select Correo as Email 
                from C_Funcionarios as cu where cu.idOrgano in (1029) AND cu.Correo IS NOT NULL AND cu.Correo != '' AND cu.activo = 1";

            var usuarios = await _dbGestion.GetRowsObject<UsuarioEmail>(query, null, false);

            var correos = usuarios
                .Where(u => !string.IsNullOrWhiteSpace(u.Email))
                .Select(u => u.Email.Trim())
                .Distinct()
                .ToArray();

            return correos;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener correos de funcionarios principales");
            return [];
        }
    }


    /// <summary>
    /// Genera el HTML para la notificación del evento según la acción realizada
    /// </summary>
    private static string GenerarHtmlNotificacionEvento(Evento evento, string accion)
    {
        var colorHeader = accion.ToLower() switch
        {
            "creado" => "#4CAF50",      // Verde
            "actualizado" => "#2196F3", // Azul
            "cancelado" => "#f44336",   // Rojo
            "seguimiento" => "#FF9800", // Naranja
            _ => "#9E9E9E"              // Gris
        };

        var iconoAccion = accion.ToLower() switch
        {
            "creado" => "✓",
            "actualizado" => "ⓘ",
            "cancelado" => "✕",
            "seguimiento" => "🔔",
            _ => "•"
        };


        return $@"
<!DOCTYPE html>
<html lang='es'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <style>
        body {{ 
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif;
            line-height: 1.6; 
            color: #333; 
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
        }}
        .email-container {{ 
            max-width: 600px; 
            margin: 20px auto; 
            background-color: #ffffff;
            border-radius: 8px;
            overflow: hidden;
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }}
        .header {{ 
            background-color: {colorHeader}; 
            color: white; 
            padding: 30px 20px; 
            text-align: center; 
        }}
        .header h1 {{ 
            margin: 0; 
            font-size: 24px; 
            font-weight: 600;
        }}
        .header .icon {{
            font-size: 48px;
            margin-bottom: 10px;
        }}
        .content {{ 
            padding: 30px 20px; 
        }}
        .field {{ 
            margin-bottom: 20px;
            border-bottom: 1px solid #e0e0e0;
            padding-bottom: 15px;
        }}
        .field:last-child {{
            border-bottom: none;
        }}
        .label {{ 
            font-weight: 600; 
            color: #555;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            display: block;
            margin-bottom: 5px;
        }}
        .value {{ 
            color: #333;
            font-size: 16px;
        }}
        .footer {{ 
            background-color: #f9f9f9;
            text-align: center; 
            padding: 20px;
            font-size: 12px; 
            color: #777;
            border-top: 1px solid #e0e0e0;
        }}
        .footer p {{
            margin: 5px 0;
        }}
        .badge {{
            display: inline-block;
            padding: 4px 8px;
            border-radius: 4px;
            font-size: 12px;
            font-weight: 600;
            background-color: {colorHeader};
            color: white;
        }}
    </style>
</head>
<body>
    <div class='email-container'>
        <div class='header'>
            <div class='icon'>{iconoAccion}</div>
            <h1>Evento {accion.ToUpper()}</h1>
        </div>
        <div class='content'>
            <div class='field'>
                <span class='label'>Nombre del Evento</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.nombre_evento)}</span>
            </div>
            <div class='field'>
                <span class='label'>Fecha y Hora</span>
                <span class='value'>{evento.fecha:dddd, dd 'de' MMMM 'de' yyyy 'a las' HH:mm}</span>
            </div>            
            <div class='field'>
                <span class='label'>Lugar</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.lugar ?? "No especificado")}</span>
            </div>
            <div class='field'>
                <span class='label'>Vestimenta</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.vestimenta ?? "No especificado")}</span>
            </div>
            <div class='field'>
                <span class='label'>Persona de Contacto</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.nombre_contacto ?? "No especificado")}</span>
            </div>
            {(!string.IsNullOrEmpty(evento.tel_contacto) ? $@"
            <div class='field'>
                <span class='label'>Teléfono de Contacto</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.tel_contacto)}</span>
            </div>" : "")}
            {(!string.IsNullOrEmpty(evento.observaciones) ? $@"
            <div class='field'>
                <span class='label'>Observaciones</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.observaciones)}</span>
            </div>" : "")}
            {(!string.IsNullOrEmpty(evento.Instruccion) ? $@"
            <div class='field'>
                <span class='label'>Instrucción</span>
                <span class='value'>{System.Security.SecurityElement.Escape(evento.Instruccion)}</span>
            </div>" : "")}
        </div>
        <div class='footer'>
            <p><strong>Sistema de Agenda</strong></p>
            <p>Este es un correo automático generado por el sistema. Por favor no responder.</p>
            <p>&copy; {DateTime.Now.Year} DIF Chiapas - Todos los derechos reservados</p>
        </div>
    </div>
</body>
</html>";
    }


}
