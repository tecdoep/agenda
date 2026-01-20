using System.ComponentModel.DataAnnotations;

namespace Agenda.Core.Models;

public class Usuario
{
    public int? id { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public string NombreUsuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El {0} es requerido")]    
    public string Login { get; set; }= string.Empty;
    public string? Contraseña { get; set; }

    [Required(ErrorMessage = "El {0} es requerido")]
    public Boolean Activo { get; set; }
    public DateTime? FechaAlta { get; set; }   

    [Required(ErrorMessage = "El {0} es requerido")]
    public string rol { get; set; } = string.Empty;

    [Required(ErrorMessage = "El {0} es requerido")]
    [EmailAddress(ErrorMessage = "El correo no es válido")]
    public string email { get; set; } = string.Empty;

    public List<UsuarioFuncionario> UsuarioFuncionarios { get; set; } = [];

    // ✅ Propiedad de navegación (helper para acceder directamente a funcionarios)
    // Esta NO se mapea a la BD, es solo para facilitar el acceso
    public List<Funcionario> Funcionarios => [.. UsuarioFuncionarios.Select(uf => uf.Funcionario)];

}
