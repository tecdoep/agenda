using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Dtos.Usuario;

/// <summary>
/// DTO para actualizar un usuario existente
/// </summary>
public class UsuarioUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Login { get; set; } = string.Empty;

    // Password opcional en updates
    [StringLength(100, MinimumLength = 6)]
    public string? Contraseña { get; set; }

    [Required]
    [EmailAddress]
    public string email { get; set; } = string.Empty;

    [Required]
    public string rol { get; set; } = string.Empty;

    public bool Activo { get; set; }

    // Lista de IDs de funcionarios
    public List<int> FuncionariosIds { get; set; } = [];
    public List<int> RolesIds { get; set; } = [];

}