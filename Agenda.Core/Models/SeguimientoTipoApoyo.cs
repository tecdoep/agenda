namespace Agenda.Core.Models;

/// <summary>
/// Tabla pivote para la relación muchos-a-muchos entre Seguimiento y TipoApoyo
/// </summary>
public class SeguimientoTipoApoyo
{
    public int Id { get; set; }
    public int SeguimientoId { get; set; }
    public Seguimiento Seguimiento { get; set; } = null!;
    public int Hombres { get; set; } = 0;
    public int Mujeres { get; set; } = 0;
    public int Otros { get; set; } = 0;
    public int Total_apoyos { get; set; } = 0;
    public int TipoApoyoId { get; set; }
    public TipoApoyo TipoApoyo { get; set; } = null!;
}
