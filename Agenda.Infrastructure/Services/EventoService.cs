using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Dtos.Reporte;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

public class EventoService(
    IDbRepositoryManager repositoryManager,
    IEventoRelationshipLoader relationshipLoader,
    IEventoGestionManager gestionManager,
    ILogger<EventoService> logger) : IEventoService
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly IEventoRelationshipLoader _relationshipLoader = relationshipLoader;
    private readonly IEventoGestionManager _gestionManager = gestionManager;
    private readonly ILogger<EventoService> _logger = logger;

    public async Task<IEnumerable<EventoResponseDto>> LoadAllEvents(string userId)
    {
        var eventsOwner = await _repositoryManager.EventoRepository.GetAll(userId);
        var eventosShared = await _repositoryManager.EventoSharedRepository.GetByUser(userId);
        var allEventos = eventsOwner.Concat(eventosShared).ToList();

        await _relationshipLoader.LoadRelationshipsBatchAsync(allEventos);
        return allEventos.ToResponseDtoList();
    }

    public async Task<IEnumerable<EventoResponseDto>> LoadTodayAndTwoDays(string userId)
    {
        var eventsOwner = await _repositoryManager.EventoRepository.GetTodayTomorroAndTwoDays(userId);
        var eventosShared = await _repositoryManager.EventoSharedRepository.GetByUserAndDate(userId);
        var allEventos = eventsOwner.Concat(eventosShared).ToList();

        await _relationshipLoader.LoadRelationshipsBatchAsync(allEventos);
        return allEventos.ToResponseDtoList();
    }
    public async Task<IEnumerable<EventoConEstatusSeguimientosDto>> LoadByFunSeguimiento(string userId)
    {
        var eventosConRelaciones = new List<EventoConEstatusSeguimientosDto>();
        var eventsOwner = await _repositoryManager.EventoRepository.GetByFunSeguimiento(userId);
        var estatusDefault = await _repositoryManager.EstatusRepository.GetById(1);
        await _relationshipLoader.LoadRelationshipsBatchAsync([.. eventsOwner]);

        foreach (var evento in eventsOwner)
        {
            var estatusSeguimiento = await _relationshipLoader.LoadEstatusSeguimientoAsync(evento.id_evento);
            var eventoConEstatus = evento.ToEventoConEstatusSeguimientosDto(
                estatusSeguimiento,
                estatusDefault);

            eventosConRelaciones.Add(eventoConEstatus);
        }

        return eventosConRelaciones;
    }
    public async Task<IEnumerable<EventoConEstatusSeguimientosDto>> LoadEventosSeguimientosAsignados(string userId)
    {
        var eventosConRelaciones = new List<EventoConEstatusSeguimientosDto>();
        var eventsOwner = await _repositoryManager.EventoRepository.GetByFunSeguimiento(userId);
        var estatusDefault = await _repositoryManager.EstatusRepository.GetById(1);
        //await _relationshipLoader.LoadRelationshipsBatchAsync([.. eventsOwner]);

        foreach (var evento in eventsOwner)
        {
            var estatusSeguimiento = await _relationshipLoader.LoadEstatusSeguimientoAsync(evento.id_evento);
            var eventoConEstatus = evento.ToEventoConEstatusSeguimientosDto(
                estatusSeguimiento,
                estatusDefault);

            eventosConRelaciones.Add(eventoConEstatus);
        }

        return eventosConRelaciones;
    }
    public async Task<EventoResponseDto?> GetById(int eventoId, string userId)
    {
        var evento = await _repositoryManager.EventoRepository.GetById(eventoId, userId);

        if (evento == null)
        {
            _logger.LogWarning("Evento {EventoId} no encontrado para usuario {UserId}", eventoId, userId);
            return null;
        }

        await _relationshipLoader.LoadRelationshipsAsync(evento);

        return evento.ToResponseDto();
    }
    public async Task<EventoResponseDto?> GetByIdFunSeguimiento(int eventoId, string userId)
    {
        var evento = await _repositoryManager.EventoRepository.GetByIdFunSeguimiento(eventoId, userId);

        if (evento == null)
        {
            _logger.LogWarning("Evento {EventoId} no encontrado para usuario {UserId}", eventoId, userId);
            return null;
        }

        await _relationshipLoader.LoadRelationshipsAsync(evento);

        return evento.ToResponseDto();
    }
    public async Task<TransactionEN<EventoResponseDto>> Create(EventoCreateDto dto, string userId)
    {
        var evento = dto.ToModel();

        var result = await _repositoryManager.EventoRepository.Insert(evento);

        if (!result.Success)
        {
            _logger.LogError("Error al crear evento: {Message}", result.Message);
            return new TransactionEN<EventoResponseDto>
            {
                Success = false,
                Message = result.Message,
                Id = 0
            };
        }
        //inserta los ids de los funcionarios a compartir
        if (dto.FuncionariosCompartidosIds != null && dto.FuncionariosCompartidosIds.Count != 0)
            await _repositoryManager.EventoSharedRepository.InsertSharedFuncionarios(result.Id, dto.FuncionariosCompartidosIds);

        if (dto.FuncionariosGestionIds.Count != 0)
        {
            try
            {
                var agendaIds = await _repositoryManager.EventoGestionRepository.SetAgendaGestion(evento) ?? [];
                await _repositoryManager.EventoGestionRepository.SetFuncionariosGestion(
                    result.Id,
                    dto.FuncionariosGestionIds,
                    agendaIds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al asignar funcionarios de gestión para evento {EventoId}", result.Id);
            }
        }

        var newEvento = await GetById(result.Id, userId);

        return new TransactionEN<EventoResponseDto>
        {
            Success = true,
            Message = "Evento creado correctamente",
            Id = result.Id,
            Data = newEvento
        };
    }
    public async Task<TransactionEN<EventoResponseDto>> Update(int eventoId, EventoUpdateDto dto, string userId)
    {
        var eventoExist = await _repositoryManager.EventoRepository.GetById(eventoId, userId);

        if (eventoExist == null)
        {
            _logger.LogWarning("Intento de actualizar evento inexistente {EventoId} por usuario {UserId}", eventoId, userId);
            return new TransactionEN<EventoResponseDto>
            {
                Success = false,
                Message = "Evento no encontrado",
                Id = eventoId
            };
        }
        dto.IdEvento = eventoExist.id_evento;
        var evento = dto.ToModel();

        var result = await _repositoryManager.EventoRepository.Update(evento, eventoExist);

        if (!result.Success)
        {
            _logger.LogError("Error al actualizar evento {EventoId}: {Message}", eventoId, result.Message);
            return new TransactionEN<EventoResponseDto>
            {
                Success = false,
                Message = result.Message,
                Id = eventoId
            };
        }

        try
        {
            await _repositoryManager.EventoSharedRepository.DeleteSharedFuncionarios(eventoId);
            if (dto.FuncionariosCompartidosIds != null && dto.FuncionariosCompartidosIds.Count != 0)
            {
                await _repositoryManager.EventoSharedRepository.InsertSharedFuncionarios(eventoId, dto.FuncionariosCompartidosIds);
            }

            await _gestionManager.ActualizarFuncionariosGestionAsync(evento, dto.FuncionariosGestionIds);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar funcionarios de gestión para evento {EventoId}", eventoId);
        }

        var eventoActualizado = await GetById(eventoId, userId);

        return new TransactionEN<EventoResponseDto>
        {
            Success = true,
            Message = "Evento actualizado correctamente",
            Id = eventoId,
            Data = eventoActualizado
        };
    }
    public async Task<TransactionEN> Delete(int eventoId, string userId)
    {
        var eventoExist = await _repositoryManager.EventoRepository.GetById(eventoId, userId);

        if (eventoExist == null)
        {
            _logger.LogWarning("Intento de eliminar evento inexistente {EventoId} por usuario {UserId}", eventoId, userId);
            return new TransactionEN { Message = "Evento no encontrado", Success = false, Id = eventoId };
        }
        var resultGestion = await _repositoryManager.EventoGestionRepository.DeleteFuncionariosByEvent(eventoId);

        if (!resultGestion.Success)
        {
            _logger.LogError("Error al eliminar funcionarios de gestión para evento {EventoId}: {Message}", eventoId, resultGestion.Message);
            return new TransactionEN { Message = resultGestion.Message, Success = false, Id = eventoId };
        }

        var resultShared = await _repositoryManager.EventoSharedRepository.DeleteSharedFuncionarios(eventoId);

        if (!resultShared.Success)
        {
            _logger.LogError("Error al eliminar funcionarios compartidos para evento {EventoId}: {Message}", eventoId, resultShared.Message);
            return new TransactionEN { Message = resultShared.Message, Success = false, Id = eventoId };
        }

        var result = await _repositoryManager.EventoRepository.Delete(eventoId);

        if (!result.Success)
        {
            _logger.LogError("Error al eliminar evento {EventoId}: {Message}", eventoId, result.Message);
            return new TransactionEN { Message = result.Message, Success = false, Id = eventoId };
        }

        return new TransactionEN { Message = "Evento eliminado correctamente", Success = true, Id = eventoId };
    }
    public async Task<TransactionEN> UpdateEstatus(int idEstatus, string idUsuario, EstatusUpdateDto eventos)
    {
        var estatus = await _repositoryManager.EstatusRepository.GetById(idEstatus);

        if (estatus == null)
        {
            _logger.LogInformation("al intentar actualizar el evento, debido a que el estatus con el id:{id} no se encontró en la base de datos", idEstatus);
            return new TransactionEN { Message = "Estatus no encontrado", Success = false, Id = 0 };
        }

        foreach (var eventoId in eventos.IdsEventos)
        {
            var eventoExist = await _repositoryManager.EventoRepository.GetById(eventoId, idUsuario);

            if (eventoExist == null)
            {
                _logger.LogInformation("al intentar actualizar el evento con el id:{id} no se encontró en la base de datos", eventoId);
                continue;
            }

            eventoExist.idEstatus = idEstatus;

            var resultEstatus = await _repositoryManager.EventoRepository.UpdateEstatus(eventoExist.id_evento, idEstatus);

            if (!resultEstatus.Success)
            {
                _logger.LogInformation("Ocurrio un error al actualizar el estatus del evento con id:{eventoId}", eventoId);
            }
        }

        return new TransactionEN { Message = "Estatus Actualizado con éxito", Success = true, Id = 0 };
    }

    public async Task<IEnumerable<EventoConEstatusSeguimientosDto>> GetFilteredSeguimiento(string userId, ReportRequest req)
    {
        var eventos = await _repositoryManager.EventoRepository.GetFiltered(userId, req.IdEstado, req.IdMpio, req.IdLocalidad, req.Search, req.From, req.To, false, req.Page, req.PageSize);
        var eventosConRelaciones = new List<EventoConEstatusSeguimientosDto>();
        var estatusDefault = await _repositoryManager.EstatusRepository.GetById(1);
        await _relationshipLoader.LoadRelationshipsBatchAsync([.. eventos]);

        foreach (var evento in eventos)
        {
            var estatusSeguimiento = await _relationshipLoader.LoadEstatusSeguimientoAsync(evento.id_evento);
            var eventoConEstatus = evento.ToEventoConEstatusSeguimientosDto(
                estatusSeguimiento,
                estatusDefault);

            eventosConRelaciones.Add(eventoConEstatus);
        }

        return eventosConRelaciones;
    }
}