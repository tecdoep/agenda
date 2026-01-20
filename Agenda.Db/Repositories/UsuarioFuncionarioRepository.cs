using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

/// <summary>
/// Repository para gestionar la tabla intermedia R_FuncionarioUsuario
/// </summary>
public class UsuarioFuncionarioRepository(IDatabaseService db) : IUsuarioFuncionarioRepository
{
    private readonly IDatabaseService _db = db;

    /// <summary>
    /// Obtiene todos los funcionarios asignados a un usuario
    /// </summary>
    public async Task<List<UsuarioFuncionario>> GetByUserId(int userId)
    {
        var parameters = new Dictionary<string, object> { { "@userId", userId } };

        var funcionarios = await _db.GetRowsObject<Funcionario>(@"
            SELECT f.id_funcionario AS IdFuncionario, 
                   f.nombre_funcionario AS NombreFuncionario,
                   f.tel_funcionario AS TelFuncionario,
                   f.cargo AS Cargo
            FROM TB_FUNCIONARIOS f
            INNER JOIN R_FuncionarioUsuario r ON f.id_funcionario = r.funcionario_id
            WHERE r.user_id = @userId",
            parameters, false);

        return [.. funcionarios.Select(f => new UsuarioFuncionario
        {
            UserId = userId,
            FuncionarioId = f.IdFuncionario,
            Funcionario = f
        })];
    }

    /// <summary>
    /// Obtiene todos los usuarios asignados a un funcionario
    /// </summary>
    public async Task<List<UsuarioFuncionario>> GetByFuncionarioId(int funcionarioId)
    {
        var parameters = new Dictionary<string, object> { { "@funcionarioId", funcionarioId } };

        var usuarios = await _db.GetRowsObject<Usuario>(@"
            SELECT u.Id, u.NombreUsuario, u.Login, u.email, u.rol, u.Activo, u.FechaAlta
            FROM C_Usuarios u
            INNER JOIN R_FuncionarioUsuario r ON u.Id = r.user_id
            WHERE r.funcionario_id = @funcionarioId",
            parameters, false);

        return [.. usuarios.Select(u => new UsuarioFuncionario
        {
            UserId = u.id!.Value,
            FuncionarioId = funcionarioId,
            Usuario = u
        })];
    }

    /// <summary>
    /// Asigna múltiples funcionarios a un usuario (SIN SQL Injection)
    /// </summary>
    public async Task SetFuncionarios(int userId, List<int> funcionariosIds)
    {
        if (funcionariosIds == null || funcionariosIds.Count == 0)
            return;

        var parameters = new Dictionary<string, object> { { "@user_id", userId } };
        var placeholders = new List<string>();

        for (int i = 0; i < funcionariosIds.Count; i++)
        {
            var paramName = $"@func{i}";
            parameters.Add(paramName, funcionariosIds[i]);
            placeholders.Add(paramName);
        }

        var query = $@"
            INSERT INTO R_FuncionarioUsuario (user_id, funcionario_id)
            SELECT @user_id, id_funcionario 
            FROM TB_FUNCIONARIOS 
            WHERE id_funcionario IN ({string.Join(",", placeholders)})
            AND NOT EXISTS (
                SELECT 1 FROM R_FuncionarioUsuario 
                WHERE user_id = @user_id 
                AND funcionario_id = id_funcionario
            )";

        await _db.ExecuteIUD(query, parameters, false, false);
    }

    /// <summary>
    /// Asigna múltiples usuarios a un funcionario (SIN SQL Injection)
    /// </summary>
    public async Task SetUsers(int funcionarioId, List<int> usuariosIds)
    {
        if (usuariosIds == null || usuariosIds.Count == 0)
            return;

        var parameters = new Dictionary<string, object> { { "@funcionario_id", funcionarioId } };
        var placeholders = new List<string>();

        for (int i = 0; i < usuariosIds.Count; i++)
        {
            var paramName = $"@user{i}";
            parameters.Add(paramName, usuariosIds[i]);
            placeholders.Add(paramName);
        }

        var query = $@"
            INSERT INTO R_FuncionarioUsuario (user_id, funcionario_id)
            SELECT Id, @funcionario_id 
            FROM C_Usuarios 
            WHERE Id IN ({string.Join(",", placeholders)})
            AND NOT EXISTS (
                SELECT 1 FROM R_FuncionarioUsuario 
                WHERE user_id = Id 
                AND funcionario_id = @funcionario_id
            )";

        await _db.ExecuteIUD(query, parameters, false, false);
    }

    /// <summary>
    /// Elimina todas las asignaciones de funcionarios de un usuario
    /// </summary>
    public async Task DeleteFuncionariosByUser(int userId)
    {
        var parameters = new Dictionary<string, object> { { "@user_id", userId } };

        await _db.ExecuteIUD(
            "DELETE FROM R_FuncionarioUsuario WHERE user_id = @user_id",
            parameters, false, false);
    }

    /// <summary>
    /// Elimina todas las asignaciones de usuarios de un funcionario
    /// </summary>
    public async Task DeleteUserByFuncionario(int funcionarioId)
    {
        var parameters = new Dictionary<string, object> { { "@funcionario_id", funcionarioId } };

        await _db.ExecuteIUD(
            "DELETE FROM R_FuncionarioUsuario WHERE funcionario_id = @funcionario_id",
            parameters, false, false);
    }

    /// <summary>
    /// Remueve una relación específica entre usuario y funcionario
    /// </summary>
    public async Task DeleteAll(int userId, int funcionarioId)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@user_id", userId },
            { "@funcionario_id", funcionarioId }
        };

        await _db.ExecuteIUD(
            "DELETE FROM R_FuncionarioUsuario WHERE user_id = @user_id AND funcionario_id = @funcionario_id",
            parameters, false, false);
    }

    /// <summary>
    /// Verifica si existe una relación entre usuario y funcionario
    /// </summary>
    public async Task<bool> ExistRelationship(int userId, int funcionarioId)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@user_id", userId },
            { "@funcionario_id", funcionarioId }
        };

        var result = await _db.ExecuteIUD(
            "SELECT COUNT(1) as Id FROM R_FuncionarioUsuario WHERE user_id = @user_id AND funcionario_id = @funcionario_id",
            parameters, true, false);

        return result.Id > 0;
    }
}