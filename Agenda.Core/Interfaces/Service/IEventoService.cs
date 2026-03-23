using Agenda.Core.Dtos.Estatus;
using Agenda.Core.Dtos.Evento;
using Agenda.Core.Models;


namespace Agenda.Core.Interfaces.Service;

/// <summary>
/// Servicio de lógica de negocio para gestión de eventos
/// </summary>
public interface IEventoService
{
    /// <summary>
    /// Obtiene todos los eventos del usuario con sus relaciones cargadas
    /// </summary>
    Task<IEnumerable<EventoResponseDto>> LoadAllEvents(string userId);

    /// <summary>
    /// Obtiene eventos de los próximos 3 días
    /// </summary>
    Task<IEnumerable<EventoResponseDto>> LoadTodayAndTwoDays(string userId);

    /// <summary>
    /// Obtiene eventos por funcionario de seguimiento
    /// </summary>
    Task<IEnumerable<EventoConEstatusSeguimientosDto>> LoadByFunSeguimiento(string userId);

    /// <summary>
    /// Obtiene un evento por ID con sus relaciones cargadas
    /// </summary>
    Task<EventoResponseDto?> GetById(int eventoId, string userId);
    Task<EventoResponseDto?> GetByIdFunSeguimiento(int eventoId, string userId);

    /// <summary>
    /// Crea un nuevo evento con sus funcionarios de gestión
    /// </summary>
    Task<TransactionEN<EventoResponseDto>> Create(EventoCreateDto dto, string userId);

    /// <summary>
    /// Actualiza un evento existente
    /// </summary>
    Task<TransactionEN<EventoResponseDto>> Update(int eventoId, EventoUpdateDto dto, string userId);

    Task<TransactionEN> Delete(int eventoId, string userId);

    Task<TransactionEN> UpdateEstatus(int idEstatus, string idUsuario, EstatusUpdateDto eventos);

    /// <summary>
    /// Obtiene funcionarios disponibles para gestión
    /// </summary>
    Task<IEnumerable<FuncionarioGestion>> ObtenerFuncionariosGestion();
}