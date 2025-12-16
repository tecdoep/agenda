using System.ComponentModel.DataAnnotations;

namespace Agenda.Models;

public class Usuario
{
    public int? id { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string NombreUsuario { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string Login { get; set; }
    public string? Contraseña { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public Boolean Activo { get; set; }
    public DateTime? FechaAlta { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string[] funcionarios { get; set; } = Array.Empty<string>();
    public string[] funcionariosNombres { get; set; } = Array.Empty<string>();

    [Required(ErrorMessage = "El {0} es requerido")]
    public string rol { get; set; }
    [Required(ErrorMessage = "El {0} es requerido")]
    public string email { get; set; }

}
