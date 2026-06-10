using Microsoft.AspNetCore.Http;

namespace Agenda.Core.Dtos.Seguimiento;

public class SeguimientoUpdateDto
{
    public int Id { get; set; }
    public string? ProyectoDonacion { get; set; } = string.Empty;
    public string? Acuerdos { get; set; } = string.Empty;
    public int Estatus_Id { get; set; }
    public string? Resultados { get; set; } = string.Empty;
    public string? Observaciones { get; set; } = string.Empty;
    public string? Mejoras { get; set; } = string.Empty;
    public int IdEvento { get; set; }
    public string SeguimientoApoyo { get; set; } = string.Empty;
    public string SeguimientoPersona { get; set; } = string.Empty;
    public string ImagenesEliminar { get; set; } = string.Empty;
    public List<IFormFile>? Imagenes { get; set; } = [];

}
