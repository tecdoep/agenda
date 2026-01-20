using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

/// <summary>
/// Repository para manejar la relación muchos-a-muchos entre Usuario y Funcionario
/// </summary>
public interface IUsuarioFuncionarioRepository
{
    /// <summary>
    /// Obtiene todas las relaciones de un usuario con sus funcionarios
    /// </summary>
    Task<List<UsuarioFuncionario>> GetByUserId(int userId);

    /// <summary>
    /// Obtiene todas las relaciones de un funcionario con sus usuarios
    /// </summary>
    Task<List<UsuarioFuncionario>> GetByFuncionarioId(int funcionarioId);

    /// <summary>
    /// Asigna uno o más funcionarios a un usuario
    /// </summary>
    Task SetFuncionarios(int userId, List<int> funcionariosIds);

    /// <summary>
    /// Asigna un funcionario a múltiples usuarios
    /// </summary>
    Task SetUsers(int funcionarioId, List<int> usuariosIds);

    /// <summary>
    /// Remueve todas las asignaciones de funcionarios de un usuario
    /// </summary>
    Task DeleteFuncionariosByUser(int userId);

    /// <summary>
    /// Remueve todas las asignaciones de usuarios de un funcionario
    /// </summary>
    Task DeleteUserByFuncionario(int funcionarioId);

    /// <summary>
    /// Remueve una relación específica
    /// </summary>
    Task DeleteAll(int userId, int funcionarioId);

    /// <summary>
    /// Verifica si existe una relación específica
    /// </summary>
    Task<bool> ExistRelationship(int userId, int funcionarioId);
}