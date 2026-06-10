using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Extensions;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Agenda.Core.Models;
using Microsoft.Extensions.Logging;

namespace Agenda.Infrastructure.Services;

public class EventoService(
    IDbRepositoryManager repositoryManager,
    IEventoNotificationService notificationService,
    ILogger<EventoService> logger) : IEventoService
{
    private readonly IDbRepositoryManager _repositoryManager = repositoryManager;
    private readonly IEventoNotificationService _notificationService = notificationService;
    private readonly ILogger<EventoService> _logger = logger;

    public async Task<IEnumerable<EventoResponseDto>> LoadAllEvents(string userId)
    {

        var eventsOwner = await _repositoryManager.EventoRepository.GetAll(userId);
        var eventosShared = await _repositoryManager.EventoSharedRepository.GetByUser(userId);
        var allEventos = eventsOwner.Concat(eventosShared);

        var eventsWithRelationships = await LoadRelationShips([.. allEventos]);

        return eventsWithRelationships;
    }

    public async Task<IEnumerable<EventoResponseDto>> LoadTodayAndTwoDays(string userId)
    {

        var eventsOwner = await _repositoryManager.EventoRepository.GetTodayTomorroAndTwoDays(userId);
        var eventosShared = await _repositoryManager.EventoSharedRepository.GetByUserAndDate(userId);
        var allEventos = eventsOwner.Concat(eventosShared);

        var eventosConRelaciones = await LoadRelationShips([.. allEventos]);

        return eventosConRelaciones;
    }

    public async Task<IEnumerable<EventoConEstatusSeguimientosDto>> LoadByFunSeguimiento(string userId)
    {
        var eventosConRelaciones = new List<EventoConEstatusSeguimientosDto>();
        var eventsOwner = await _repositoryManager.EventoRepository.GetByFunSeguimiento(userId);
        var estatusDefault = await _repositoryManager.EstatusRepository.GetById(1);

        foreach (var evento in eventsOwner)
        {
            await LoadEventRelationShip(evento);
            var estatusSeguimiento = await LoadEstatusSeguimiento(evento.id_evento);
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

        await LoadEventRelationShip(evento);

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

        await LoadEventRelationShip(evento);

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

        await EnviarNotificacionEventoCreado(result.Id, evento);

        if (evento.idFunSeguimiento != null)
        {
            await EnviarNotificacionSeguimiento(result.Id, evento);
        }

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
            await ActualizarFuncionariosGestion(evento, dto.FuncionariosGestionIds);
            await EnviarNotificacionEventoActualizado(eventoId, evento);
            if(eventoExist.idFunSeguimiento!=evento.idFunSeguimiento)
            {
               await EnviarNotificacionSeguimiento(eventoId, evento);
            }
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

    public async Task<IEnumerable<FuncionarioGestion>> ObtenerFuncionariosGestion()
    {
        return await _repositoryManager.EventoRepository.FuncionariosGestion();
    }

    #region Métodos Privados - Carga de Relaciones


    private async Task<List<EventoResponseDto>> LoadRelationShips(List<Evento> eventos)
    {
        foreach (var evento in eventos)
        {
            await LoadEventRelationShip(evento);
        }

        /*
        var funcionariosIds = eventos.Select(e => e.funcionario_id).Distinct().ToList();
        var estadosIds = eventos.Select(e => e.idEstado).Distinct().ToList();
        var municipiosIds = eventos.Select(e => e.idMpio).Distinct().ToList();
        var eventosIds = eventos.Select(e => e.id_evento).ToList();
        var estatusIds = eventos.Select(e => e.idEstatus).Distinct().ToList();

        var FuncionariosTask = LoadFuncionarios(funcionariosIds);
        var EstadosTask = LoadEstados(estadosIds);
        var MunicipiosTask = LoadMunicipios(municipiosIds, estadosIds);
        var EventosGestionTask = CargarEventosGestionBatch(eventosIds);
        var EstatusTask = LoadEstatus(estatusIds);

        await Task.WhenAll(
            FuncionariosTask,
            EstadosTask,
            MunicipiosTask,
            EventosGestionTask,
            EstatusTask
         );

        var funcionarios = await FuncionariosTask;
        var estados = await EstadosTask;
        var municipios = await MunicipiosTask;
        var eventosGestion = await EventosGestionTask;
        var estatus = await EstatusTask;

        //  Crear diccionarios para lookup O(1)
        var funcionariosDict = funcionarios.ToDictionary(f => f.IdFuncionario);
        var estadosDict = estados.ToDictionary(e => e.idEstado);
        var municipiosDict = municipios.ToDictionary(m => m.idMpio);
        var estatusDict = estatus.ToDictionary(e => e.Id);
        var eventosGestionDict = eventosGestion
            .GroupBy(eg => eg.EventoId)
            .ToDictionary(g => g.Key, g => g.ToList());

        // Asignar relaciones (lookup O(1) en lugar de O(N))
        foreach (var evento in eventos)
        {
            evento.Funcionario = funcionariosDict.GetValueOrDefault(evento.funcionario_id);
            evento.Estado = estadosDict.GetValueOrDefault(evento.idEstado);
            evento.Municipio = municipiosDict.GetValueOrDefault(evento.idMpio);
            evento.Estatus = estatusDict.GetValueOrDefault(evento.idEstatus);
            evento.EventosGestion = eventosGestionDict.GetValueOrDefault(evento.id_evento, []);
        }
        */
        // Mapear a DTOs
        return eventos.ToResponseDtoList();
    }

    private async Task LoadEventRelationShip(Evento evento)
    {
        var FuncionarioTask = _repositoryManager.FuncionarioRepository.GetById(evento.funcionario_id);
        var FuncionarioSeguimientoTask = _repositoryManager.FuncionarioRepository.GetById(evento.idFunSeguimiento ?? 0);
        var EstadoTask = _repositoryManager.EstadoRepository.GetById(evento.idEstado);
        var MunicipioTask = _repositoryManager.MunicipioRepository.GetById(evento.idMpio);
        var EventosGestionTask = _repositoryManager.EventoGestionRepository.GetGestionByEvent(evento.id_evento);
        var EstusTask = _repositoryManager.EstatusRepository.GetById(evento.idEstatus);

        await Task.WhenAll(
            FuncionarioTask,
            FuncionarioSeguimientoTask,
            EstadoTask,
            MunicipioTask,
            EventosGestionTask,
            EstusTask);

        evento.Funcionario = await FuncionarioTask;
        evento.FuncionarioSeguimiento = await FuncionarioSeguimientoTask;
        evento.Estado = await EstadoTask;
        evento.Municipio = await MunicipioTask;
        evento.EventosGestion = await EventosGestionTask;
        evento.Estatus = await EstusTask;
    }

    private async Task<Estatus?> LoadEstatusSeguimiento(int evento_id)
    {
        var EstusTask = await _repositoryManager.SeguimientoRepository.GetEstatusSegumientoByIdEvento(evento_id);
        return EstusTask;
    }


    private async Task<List<Funcionario>> LoadFuncionarios(List<int> ids)
    {
        if (ids.Count == 0) return [];
        var todos = await _repositoryManager.FuncionarioRepository.GetAll();
        return [.. todos.Where(f => ids.Contains(f.IdFuncionario))];
    }

    private async Task<List<Estado>> LoadEstados(List<int> ids)
    {
        if (ids.Count == 0) return [];

        var todos = await _repositoryManager.EstadoRepository.GetAll();
        return [.. todos.Where(e => ids.Contains(e.idEstado))];
    }

    private async Task<List<Municipio>> LoadMunicipios(List<int> ids, List<int> idsEstado)
    {
        if (ids.Count == 0) return [];
        var municipios = new List<Municipio>();
        foreach (var idEstado in idsEstado)
        {
            var mpios = await _repositoryManager.MunicipioRepository.FilterById(idEstado);
            municipios.AddRange(mpios);
        }

        return [.. municipios.Where(m => ids.Contains(m.idMpio))];
    }

    private async Task<List<Estatus>> LoadEstatus(List<int> ids)
    {
        if (ids.Count == 0) return [];

        var todos = await _repositoryManager.EstatusRepository.GetAll();
        return [.. todos.Where(e => ids.Contains(e.Id))];
    }

    private async Task<List<EventoGestion>> CargarEventosGestionBatch(List<int> eventosIds)
    {
        if (eventosIds.Count == 0) return [];

        var tasks = eventosIds.Select(id =>
            _repositoryManager.EventoGestionRepository.GetGestionByEvent(id));

        var results = await Task.WhenAll(tasks);
        return [.. results.SelectMany(x => x)];
    }

    #endregion

    #region Métodos Privados - Funcionarios de Gestión

    /// <summary>
    /// Actualiza los funcionarios de gestión de un evento
    /// </summary>
    private async Task ActualizarFuncionariosGestion(Evento evento, List<int> nuevosFuncionariosIds)
    {
        var funcionariosActuales = await _repositoryManager.EventoGestionRepository.GetFuncionariosByEvent(evento.id_evento);

        var funcionariosActualesIds = funcionariosActuales
            .Select(uf => uf.FuncionarioId)
            .OrderBy(id => id)
            .ToList();

        var agendaIds = funcionariosActuales
            .Select(uf => uf.AgendaId)
            .ToList();

        var ordenadosNuevos = nuevosFuncionariosIds.OrderBy(id => id).ToList();

        // Solo actualizar si cambiaron
        if (!funcionariosActualesIds.SequenceEqual(ordenadosNuevos))
        {
            _logger.LogDebug(
                "Actualizando funcionarios de gestión para evento {EventoId}: {OldCount} -> {NewCount}",
                evento.id_evento, funcionariosActualesIds.Count, ordenadosNuevos.Count);

            await _repositoryManager.EventoGestionRepository.DeleteAgendaGestion(agendaIds);
            await _repositoryManager.EventoGestionRepository.DeleteFuncionariosByEvent(evento.id_evento);

            if (ordenadosNuevos.Count != 0)
            {
                var agendaIdsNew = await _repositoryManager.EventoGestionRepository.SetAgendaGestion(evento);
                await _repositoryManager.EventoGestionRepository.SetFuncionariosGestion(
                    evento.id_evento,
                    ordenadosNuevos,
                    agendaIdsNew);
            }
        }
    }

    #endregion

    #region Métodos Privados - Notificaciones

    private async Task EnviarNotificacionEventoCreado(int eventoId, Evento evento)
    {
        try
        {
            var vestimentaCat = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
            evento.vestimenta = vestimentaCat?.tipo_vestimenta ?? "";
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
            var vestimentaCat = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
            evento.vestimenta = vestimentaCat?.tipo_vestimenta ?? "";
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
            var vestimentaCat = await _repositoryManager.TipoVestimentaRepository.GetById(evento.tipo_vestimenta ?? 0);
            evento.vestimenta = vestimentaCat?.tipo_vestimenta ?? "";
            await _notificationService.NotificarSeguimientoEvento(eventoId, evento);

            _logger.LogInformation("Notificación de seguimiento de evento enviada: {EventoId}", eventoId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar notificación de seguimiento de evento {EventoId}", eventoId);
        }
    }
    #endregion
}