using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Usuario;

/// <summary>
/// DTO para crear un nuevo usuario
/// </summary>
public class UsuarioCreateDto
{
    [Required(ErrorMessage = "El nombre de usuario es requerido")]
    [StringLength(100)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El login es requerido")]
    [StringLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es requerida")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre 6 y 100 caracteres")]
    public string Contraseña { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es requerido")]
    [EmailAddress(ErrorMessage = "El email no es válido")]
    public string email { get; set; } = string.Empty;

    [Required(ErrorMessage = "El rol es requerido")]
    public string rol { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;

    // Lista de IDs de funcionarios (tipo correcto)
    public List<int> FuncionariosIds { get; set; } = [];
    // Ids de roles a registrar para el usuario
    public List<int> RolesIds { get; set; } = [];

    
}