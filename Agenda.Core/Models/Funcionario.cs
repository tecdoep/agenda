namespace Agenda.Core.Models;

public class Funcionario
{
    // ✅ PascalCase
    public int IdFuncionario { get; set; }
    public string NombreFuncionario { get; set; } = string.Empty;
    public string TelFuncionario { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;

    // ✅ Navigation Properties (1:N)
    // Un Funcionario puede tener muchos eventos asignados
    public List<Evento> EventosAsignados { get; set; } = [];

    // ✅ Relación muchos-a-muchos con Usuario (ya la tienes)
    public List<UsuarioFuncionario> UsuarioFuncionarios { get; set; } = [];

    // ✅ Relación muchos-a-muchos con EventosGestion
    public List<EventoGestion> EventosGestion { get; set; } = [];

    // ✅ Propiedad de navegación
    public List<Usuario> Usuarios => UsuarioFuncionarios
        .Select(uf => uf.Usuario)
        .ToList();
}
