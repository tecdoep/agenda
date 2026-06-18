using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Evento;

/// <summary>
/// DTO para crear un nuevo evento
/// </summary>
public class EventoCreateDto
{
    [Required(ErrorMessage = "El nombre del evento es requerido")]
    [StringLength(2000)]
    public string NombreEvento { get; set; } = string.Empty;
    [Required(ErrorMessage = "La fecha de inicio es requerida")]
    public DateTime Fecha { get; set; }
    [Required(ErrorMessage = "La fecha de fin es requerida")]
    public DateTime Fin { get; set; }
    [Required(ErrorMessage = "El lugar es requerido")]
    [StringLength(300)]
    public string Lugar { get; set; } = string.Empty;
    [StringLength(255)]
    public string? NombreContacto { get; set; }
    public string? TelContacto { get; set; }
    public int NoAsistentes { get; set; }
    [Required(ErrorMessage = "El estado es requerido")]
    public int IdEstado { get; set; }
    [Required(ErrorMessage = "El municipio es requerido")]
    public int IdMunicipio { get; set; }
    [Required(ErrorMessage = "La localidad es requerida")]
    public int IdLocalidad { get; set; }
    [Required(ErrorMessage = "El funcionario responsable es requerido")]
    public int IdFuncionario { get; set; }
    public int? IdFunSeguimiento { get; set; }
    public string? TelFuncionario { get; set; }
    public int? IdTipoVestimenta { get; set; }
    [StringLength(7000)]
    public string? Observaciones { get; set; }
    public string Color { get; set; } = "#3788d8";    
    public List<int> FuncionariosGestionIds { get; set; } = [];
    public List<int>? FuncionariosCompartidosIds { get; set; } = [];
    [StringLength(255)]
    public string Instruccion { get; set; } = string.Empty;
}