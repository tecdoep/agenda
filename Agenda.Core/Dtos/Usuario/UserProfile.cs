using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Usuario;

public class UserProfile
{
    [Required(ErrorMessage = "El nombre es requerido")]
    [StringLength(100, ErrorMessage = "El nombre debe tener máximo 100 caracteres")]
    public required string NombreUsuario { get; set; }

    [Required(ErrorMessage = "El correo es requerido")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
    [StringLength(100, ErrorMessage = "El correo debe tener máximo 100 caracteres")]
    public required string email { get; set; }
    public string? Password { get; set; } = null;
}
