using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

public class EventoServiceNotificationDecorator(
    IEventoService inner,
    IEventoNotificationService notificationService,
    IDbRepositoryManager repositoryManager,
    ILogger<EventoServiceNotificationDecorator> logger) : IEventoService
{
    private readonly IEventoService _inner = inner;
    private readonly IEventoNotificationService _notificationService = notificationService;
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly ILogger<EventoServiceNotificationDecorator> _logger = logger;

    public async Task<IEnumerable<EventoResponseDto>> LoadAllEvents(string userId)
        => await _inner.LoadAllEvents(userId);

    public async Task<IEnumerable<EventoResponseDto>> LoadTodayAndTwoDays(string userId)
        => await _inner.LoadTodayAndTwoDays(userId);

    public async Task<IEnumerable<EventoConEstatusSeguimientosDto>> LoadByFunSeguimiento(string userId)
        => await _inner.LoadByFunSeguimiento(userId);

    public async Task<IEnumerable<EventoSeguiminentoDto>> GetFilteredSeguimiento(string userId, ReportSeguimientoRequest req)
        => await _inner.GetFilteredSeguimiento(userId, req);

    public async Task<EventoResponseDto?> GetById(int eventoId, string userId)
        => await _inner.GetById(eventoId, userId);

    public async Task<EventoResponseDto?> GetByIdFunSeguimiento(int eventoId, string userId)
        => await _inner.GetByIdFunSeguimiento(eventoId, userId);

    public async Task<TransactionEN<EventoResponseDto>> Create(EventoCreateDto dto, string userId)
    {
        var result = await _inner.Create(dto, userId);

        if (result.Success)
        {
            var evento = await ResolveEventoWithVestimenta(dto.ToModel());
            await EnviarNotificacionEventoCreado(result.Id, evento);

            if (evento.idFunSeguimiento != null)
            {
                await EnviarNotificacionSeguimiento(result.Id, evento);
            }
        }

        return result;
    }

    public async Task<TransactionEN<EventoResponseDto>> Update(int eventoId, EventoUpdateDto dto, string userId)
    {
        var result = await _inner.Update(eventoId, dto, userId);

        if (result.Success && result.Data != null)
        {
            var evento = dto.ToModel();
            evento.id_evento = eventoId;
            await EnviarNotificacionEventoActualizado(eventoId, evento);

            if (dto.IdFunSeguimiento != null)
            {
                await EnviarNotificacionSeguimiento(eventoId, evento);
            }
        }

        return result;
    }

    public async Task<TransactionEN> Delete(int eventoId, string userId)
        => await _inner.Delete(eventoId, userId);

    public async Task<TransactionEN> UpdateEstatus(int idEstatus, string idUsuario, EstatusUpdateDto eventos)
        => await _inner.UpdateEstatus(idEstatus, idUsuario, eventos);

    private async Task<Evento> ResolveEventoWithVestimenta(Evento evento)
    {
        var vestimentaCat = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
        evento.vestimenta = vestimentaCat?.tipo_vestimenta ?? "";
        return evento;
    }

    private async Task EnviarNotificacionEventoCreado(int eventoId, Evento evento)
    {
        try
        {
            await _notificationService.NotificarEventoCreado(eventoId, evento);
            _logger.LogInformation("Notificación de evento creado enviada: {EventoId}", eventoId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar notificación de evento creado {EventoId}", eventoId);
        }
    }

    private async Task EnviarNotificacionEventoActualizado(int eventoId, Evento evento)
    {
        try
        {
            await _notificationService.NotificarEventoActualizado(eventoId, evento);
            _logger.LogInformation("Notificación de evento actualizado enviada: {EventoId}", eventoId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar notificación de evento actualizado {EventoId}", eventoId);
        }
    }

    private async Task EnviarNotificacionSeguimiento(int eventoId, Evento evento)
    {
        try
        {
            await _notificationService.NotificarSeguimientoEvento(eventoId, evento);
            _logger.LogInformation("Notificación de seguimiento de evento enviada: {EventoId}", eventoId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar notificación de seguimiento de evento {EventoId}", eventoId);
        }
    }
}
