using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Models;

public class Evento
{
    public int id_evento { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string nombre_evento { get; set; } = string.Empty;
    [Required(ErrorMessage = "El {0} es requerido")]
    public DateTime fecha { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public DateTime fin { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public string lugar { get; set; } = string.Empty;
    [Required(ErrorMessage = "El {0} es requerido")]
    public string? nombre_contacto { get; set; } = string.Empty;
    public string? tel_contacto { get; set; }
    public int no_asistentes { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idEstado { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idMpio { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idLocalidad { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int funcionario_id { get; set; }
    public int? idFunSeguimiento { get; set; }
    public string? tel_funcionario { get; set; }
    public int? tipo_vestimenta { get; set; }
    public string vestimenta { get; set; } = string.Empty;
    public string? observaciones { get; set; } = string.Empty;
    public string? acuerdos { get; set; } = string.Empty;
    public int? Dia { get; set; }
    public string color { get; set; } = string.Empty;
    public Estado? Estado { get; set; }
    public Municipio? Municipio { get; set; }
    public Funcionario? Funcionario { get; set; }
    public Funcionario? FuncionarioSeguimiento { get; set; }
    public int idEstatus { get; set; }
    public Estatus? Estatus { get; set; }
    public string? TipoEvento { get; set; }
    public int? CompartidoId { get; set; }
    public string? CompartidoNombre { get; set; }
    //relacion de muchos a muchos con funcionarios compartidos
    public List<EventoFuncionario> EventoFuncionarios { get; set; } = [];

    // relacion de muchos a muchos con los requerimientos
    public List<EventoRequerimiento> EventoRequerimientos { get; set; } = [];

    // Relación muchos-a-muchos con FuncionariosGestion
    public List<EventoGestion> EventosGestion { get; set; } = [];
    public List<EventoFuncionario> FuncionariosCompartidos { get; set; } = [];

    // Relación 1:N con Seguimientos (un Evento puede tener muchos Seguimientos)
    public List<Seguimiento> Seguimientos { get; set; } = [];

    // Helper para acceder a funcionarios de gestión
    public List<int> FuncionariosGestionIds => [.. EventosGestion.Select(eg => eg.FuncionarioId)];
    public string Instruccion { get; set; }= string.Empty;

}
