namespace Agenda.Core.Models;
/// <summary>
/// Representa la relación muchos-a-muchos entre Usuario y Funcionario
/// Tabla: R_FuncionarioUsuario
/// </summary>
public class UsuarioFuncionario
{
    public int UserId { get; set; }
    public int FuncionarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public Funcionario Funcionario { get; set; } = null!;    
    public DateTime FechaAsignacion { get; set; } = DateTime.UtcNow;
}