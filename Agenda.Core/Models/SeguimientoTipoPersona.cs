namespace Agenda.Core.Models;

/// <summary>
/// Tabla pivote para la relación muchos-a-muchos entre Seguimiento y TipoPersona
/// </summary>
public class SeguimientoTipoPersona
{
    public int Id { get; set; }
    public int SeguimientoId { get; set; }
    public Seguimiento Seguimiento { get; set; } = null!;

    public int TipoPersonaId { get; set; }
    public TipoPersona TipoPersona { get; set; } = null!;
}
