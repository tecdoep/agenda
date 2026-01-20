namespace Agenda.Core.Models;

/// <summary>
/// Representa la relación muchos-a-muchos entre Evento y Funcionarios de Gestión
/// Tabla: Evento_Gestion
/// </summary>
public class EventoGestion
{
    public int EventoId { get; set; }
    public int FuncionarioId { get; set; }
    public int? AgendaId { get; set; }    
    // Navigation Properties
    public Evento Evento { get; set; } = null!;  
    // Campos adicionales
    public DateTime? FechaAsignacion { get; set; } = DateTime.UtcNow;
}