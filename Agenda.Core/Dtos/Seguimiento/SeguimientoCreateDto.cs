using Microsoft.AspNetCore.Http;
namespace Agenda.Core.Dtos.Seguimiento;

public class SeguimientoCreateDto
{
    public string? ProyectoDonacion { get; set; } = string.Empty;
    public string? Acuerdos { get; set; } = string.Empty;
    public string? Resultados { get; set; } = string.Empty;
    public string? Observaciones { get; set; } = string.Empty;
    public string? Mejoras { get; set; } = string.Empty;
    public int IdEvento { get; set; }
    public int Estatus_Id { get; set; }
    public string SeguimientoApoyo { get; set; } = string.Empty;
    public string SeguimientoPersona { get; set; } = string.Empty;
    public List<IFormFile>? Imagenes { get; set; } = [];


}

public class SeguimientoApoyosCreateDto
{
    public int IdTipoApoyo { get; set; }
    public int Hombres { get; set; }
    public int Mujeres { get; set; }
    public int Otros { get; set; }
    public int TotalApoyos { get; set; }
}

public class SeguimientoTipoPersonaCreateDto
{
    public int IdTipoPersona { get; set; }
}