using Agenda.Core.Dtos.Evento;

namespace Agenda.Core.Dtos.Seguimiento;

/// <summary>
/// DTO para la respuesta de un seguimiento con sus relaciones
/// </summary>
public class SeguimientoResponseDto
{
    public int Id { get; set; }
    public string Proyecto { get; set; } = string.Empty;
    public string Acuerdos { get; set; } = string.Empty;
    public string Resultados { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public string Mejoras { get; set; } = string.Empty;
    public int Estatus_Id { get; set; }
    public int EventoId { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public List<Apoyos> SeguimientoApoyo { get; set; } = [];
    public List<TipoPersonaDto> SeguimientoPersona { get; set; } = [];
    public List<string> Imagenes { get; set; } = [];
}

/// <summary>
/// DTO para tipo de apoyo
/// </summary>
public class Apoyos
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Hombres { get; set; }
    public int Mujeres { get; set; }
    public int Otros { get; set; }
    public int TotalApoyos { get; set; }
}

/// <summary>
/// DTO para tipo de persona
/// </summary>
public class TipoPersonaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

/// <summary>
/// DTO para la respuesta de evento con sus seguimientos
/// </summary>
public class EventoConSeguimientosDto
{
    public int IdEvento { get; set; }
    public string NombreEvento { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public DateTime Fin { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public string? NombreContacto { get; set; }
    public string? TelContacto { get; set; }
    public int NoAsistentes { get; set; }
    public int IdEstado { get; set; }
    public string NombreEstado { get; set; } = string.Empty;
    public int IdMunicipio { get; set; }
    public string NombreMunicipio { get; set; } = string.Empty;
    public int IdLocalidad { get; set; }
    public string NombreLocalidad { get; set; } = string.Empty;
    public int IdEstatus { get; set; }
    public string Estatus { get; set; } = string.Empty;
    public int IdFuncionario { get; set; }
    public int? IdFunSeguimiento { get; set; }
    public string NombreFuncionarioSeguimiento = string.Empty;
    public string NombreFuncionario { get; set; } = string.Empty;
    public string? TelFuncionario { get; set; }
    public int? IdTipoVestimenta { get; set; }
    public string NombreVestimenta { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public string? Acuerdos { get; set; }
    public string Color { get; set; } = string.Empty;
    public int? Dia { get; set; }
    public string? TipoEvento { get; set; }
    public int? CompartidoId { get; set; }
    public string? CompartidoNombre { get; set; }
    public List<FuncionarioGestionDto> FuncionariosGestion { get; set; } = [];
    public string Instruccion { get; set; } = string.Empty;
    public List<SeguimientoResponseDto> Seguimientos { get; set; } = [];
}

public class ArchivoPrivadoDto
{
    public Stream Contenido { get; set; }
    public string ContentType { get; set; }
    public string Nombre { get; set; }
}