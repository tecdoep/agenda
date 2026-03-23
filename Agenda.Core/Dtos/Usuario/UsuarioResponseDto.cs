namespace Agenda.Core.Dtos.Usuario;

/// <summary>
/// DTO para devolver información del usuario con sus funcionarios
/// </summary>
public class UsuarioResponseDto
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime? FechaAlta { get; set; }

    // ✅ Lista de funcionarios asignados
    public List<FuncionarioSimpleDto> Funcionarios { get; set; } = new();
}

public class FuncionarioSimpleDto
{
    public int IdFuncionario { get; set; }
    public string NombreFuncionario { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public string TelFuncionario { get; set; } = string.Empty;
}