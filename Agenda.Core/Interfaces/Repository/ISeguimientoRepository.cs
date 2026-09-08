using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

/// <summary>
/// Interfaz específica para operaciones de Seguimiento
/// </summary>
public interface ISeguimientoRepository : IReadRepository<Seguimiento>, IWriteRepository<Seguimiento>
{
    /// <summary>
    /// Obtiene el seguimiento de un evento específico (sin relaciones cargadas)
    /// </summary>
    Task<Seguimiento?> GetByEventoId(int eventoId);
    /// <summary>
    /// Obtiene un seguimiento con sus detalles completos
    /// </summary>
    Task<Seguimiento?> GetByIdWithDetails(int id);
    /// <summary>
    /// Obtiene los tipos de apoyo de un seguimiento
    /// </summary>
    Task<List<SeguimientoTipoApoyo>> GetTiposApoyoBySeguimientoId(int seguimientoId);
    /// <summary>
    /// Obtiene los tipos de persona de un seguimiento
    /// </summary>
    Task<List<SeguimientoTipoPersona>> GetTiposPersonaBySeguimientoId(int seguimientoId);
    Task<Estatus?> GetEstatusSegumientoByIdEvento(int eventoId);
    Task<TransactionEN> InsertSeguimientoApoyo(SeguimientoTipoApoyo seguimientoTipoApoyo);
    Task<TransactionEN> InsertSeguimientoPersona(SeguimientoTipoPersona seguimientoTipoPersona);
    Task<TransactionEN> DeleteApoyosSeguimiento(int seguimientoId);
    Task<TransactionEN> DeleteTipoPersonasSeguimiento(int seguimientoId);

}
