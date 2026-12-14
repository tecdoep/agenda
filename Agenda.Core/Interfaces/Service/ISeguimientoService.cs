using Agenda.Core.Dtos.Seguimiento;
using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

/// <summary>
/// Servicio para gestionar seguimientos de eventos
/// </summary>
public interface ISeguimientoService
{
    /// <summary>
    /// Obtiene el evento con todos sus seguimientos (incluyendo tipos de apoyo y personas)
    /// </summary>
    Task<EventoConSeguimientosDto?> GetByEventoId(int eventoId, string userId);

    /// <summary>
    /// Obtiene un seguimiento específico con todos sus detalles
    /// </summary>
    Task<Seguimiento?> GetByIdWithDetails(int id, string userId);

    /// <summary>
    /// Crea un nuevo seguimiento para un evento
    /// </summary>
    Task<TransactionEN> Create(int eventoId, SeguimientoCreateDto seguimiento, string userId);

    /// <summary>
    /// Actualiza un seguimiento existente
    /// </summary>
    Task<TransactionEN> Update(int idSeguimiento, SeguimientoUpdateDto dto, string userId);

    /// <summary>
    /// Elimina un seguimiento
    /// </summary>
    Task<TransactionEN> Delete(int id, string userId);

    Task<ArchivoPrivadoDto?> GetImage(int idSeguimiento, string filename);
    


}
