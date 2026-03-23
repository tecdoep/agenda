using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Evento;

public class EventoDto
{
    public int? id_evento { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string nombre_evento { get; set; } = string.Empty;
    [Required(ErrorMessage = "El {0} es requerido")]
    public DateTime fecha { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public DateTime fin { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public string lugar { get; set; } = string.Empty;
    [Required(ErrorMessage = "El {0} es requerido")]
    public string nombre_contacto { get; set; } = string.Empty;
    public string tel_contacto { get; set; } = string.Empty;
    public int no_asistentes { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idEstado { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idMpio { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int idLocalidad { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public int funcionario { get; set; }
    public string tel_funcionario { get; set; } = string.Empty;
    public int tipo_vestimenta { get; set; }
    public string observaciones { get; set; } = string.Empty;
    public string acuerdos { get; set; } = string.Empty;
    public int dia { get; set; }
}
