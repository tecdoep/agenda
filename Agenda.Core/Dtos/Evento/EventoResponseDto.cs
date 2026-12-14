namespace Agenda.Core.Dtos.Evento;

/// <summary>
/// DTO para devolver información completa del evento
/// </summary>
public class EventoResponseDto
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
    public string NombreFuncionarioSeguimiento { get; set; } = string.Empty;
    public string NombreFuncionario { get; set; } = string.Empty;
    public string? TelFuncionario { get; set; }

    public int? IdTipoVestimenta { get; set; }
    public string NombreVestimenta { get; set; } = string.Empty;

    public string? Observaciones { get; set; }
    public string? Acuerdos { get; set; }
    
    public string Color { get; set; } = string.Empty;
    public int? Dia { get; set; }
    public string? TipoEvento { get; set; }
    public int? CompatidoId { get; set; }
    public string? CompartidoNombre { get; set; }    
    public List<FuncionarioGestionDto> FuncionariosGestion { get; set; } = [];
    public List<EventoFuncionarioDto> FuncionariosCompartidos { get; set; } = [];
    public string Instruccion { get; set; } = string.Empty;
}

public class EventoConEstatusSeguimientosDto : EventoResponseDto
{
    public int IdEstatusSeguimiento { get; set; }
    public string NombreEstatusSeguimiento { get; set; } = string.Empty;
}

public class EventoSeguiminentoDto
{
    public int IdEvento { get; set; }
    public string NombreEvento { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public DateTime Fin { get; set; }
    public string Lugar { get; set; } = string.Empty;
    public int IdEstatusSeguimiento { get; set; }
    public string NombreEstatusSeguimiento { get; set; } = string.Empty;
    public string FuncionarioResponsable { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
}
public class FuncionarioGestionDto
{
    public int IdFuncionario { get; set; }
    public string NombreFuncionario { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public int? AgendaId { get; set; }
}

public class EventoFuncionarioDto
{
    public int Id { get; set; }
    public int IdFuncionario { get; set; }
    public string NombreFuncionario { get; set; } = string.Empty;
}