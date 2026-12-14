using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IEventoRepository
{
    Task<IEnumerable<Evento>> GetAll(string userId);
    Task<IEnumerable<Evento>> GetTodayTomorroAndTwoDays(string userId);
    Task<IEnumerable<Evento>> GetByFunSeguimiento(string userId);
    Task<Evento?> GetById(int id, string userId);
    Task<Evento?> GetByIdAndIdFunSeguimiento(int id, string userId);
    Task<Evento?> GetByIdFunSeguimiento(int id, string userId);
    Task<TransactionEN> Insert(Evento evento);
    Task<TransactionEN> Update(Evento evento, Evento eventoExist);
    Task<TransactionEN> Delete(int idEvento);
    Task<IEnumerable<Evento>> GetFiltered(string userId, int? idEstado = null, int[]? idMpio = null, int? idLocalidad = null, string? search = null, DateTime? from = null, DateTime? to = null, int? page = null, int? pageSize = null, bool? isFunSeguimiento = false, int[]? idsSeguimientos = null, int[]? idsFunSeguimientos = null);
    Task<TransactionEN> UpdateEstatus(int idEvento, int idEstatus);
    /// <summary>
    /// Actualiza el estatus de varios eventos en una sola consulta, solo si el usuario tiene acceso al evento.
    /// Devuelve la cantidad de eventos actualizados.
    /// </summary>
    Task<int> UpdateEstatusBulk(IEnumerable<int> idsEventos, int idEstatus, string userId);
}