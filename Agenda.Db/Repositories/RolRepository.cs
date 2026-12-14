using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class RolRepository(IDatabaseService db) : IRolRepository
{
    private readonly IDatabaseService _db = db;

    public async Task<IEnumerable<Rol>> GetAll()
    {
        return await _db.GetRowsObject<Rol>("SELECT Id, Nombre, Descripcion FROM C_Roles", null, false);
    }

    public Task<Rol?> GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Rol>> GetByIdsAsync(IEnumerable<int> ids)
    {
        throw new NotImplementedException();
    }

    public async Task<TransactionEN> AsignarRolAUsuario(int usuarioId, int rolId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@usuarioId", usuarioId },
            { "@rolId", rolId }
        };

        return await _db.ExecuteIUD(@"
        INSERT INTO R_UsuarioRol (UsuarioId, RolId)  
        VALUES (@usuarioId, @rolId)", Params, false, false);
    }

    public async Task<List<Rol>> GetRolesByUserId(int usuarioId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@usuarioId", usuarioId }
        };
        return await _db.GetRowsObject<Rol>(@"
        SELECT r.Id, r.Nombre, r.Descripcion
        FROM C_Roles r
        INNER JOIN R_UsuarioRol ur ON r.Id = ur.RolId
        WHERE ur.UsuarioId = @usuarioId", Params, false);
    }

    public async Task<TransactionEN> RemoverRolDeUsuario(int usuarioId, int rolId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@usuarioId", usuarioId },
            { "@rolId", rolId }
        };
        return await _db.ExecuteIUD(@"
        DELETE FROM R_UsuarioRol 
        WHERE UsuarioId = @usuarioId AND RolId = @rolId", Params, false, false);
    }
}
