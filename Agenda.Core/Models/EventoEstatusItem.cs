namespace Agenda.Core.Models;

/// <summary>
/// Proyección interna para resolver el último estatus de seguimiento por evento en una sola consulta.
/// </summary>
public class EventoEstatusItem
{
    public int EventoId { get; set; }
    public int? EstatusId { get; set; }
    public string? EstatusNombre { get; set; }
}
