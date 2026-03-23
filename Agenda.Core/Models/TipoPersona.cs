using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Models;

public class TipoPersona
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string Nombre { get; set; } = string.Empty;

    public int Userid_created_at { get; set; }
    public int Userid_updated_at { get; set; }

    // ✅ Relación muchos-a-muchos con Seguimiento (tabla pivote)
    public List<SeguimientoTipoPersona> SeguimientosTiposPersona { get; set; } = [];

    // ✅ Propiedad de navegación directa (helper)
    public List<Seguimiento> Seguimientos => [.. SeguimientosTiposPersona.Select(stp => stp.Seguimiento)];
}
