using Agenda.Core.Interfaces.Repository;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;


public class PermisoRepository(IDatabaseService db) : IPermisoRepository
{   
    public async Task<IEnumerable<string>> GetCodigosPermisoPorUsuarioId(int usuarioId)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@usuarioId", usuarioId }
        };
        
        string query = @"
            SELECT DISTINCT p.NombreCodigo 
            FROM C_Usuarios u
            INNER JOIN R_UsuarioRol ur ON u.Id = ur.UsuarioId
            INNER JOIN C_Roles r       ON ur.RolId = r.Id
            INNER JOIN R_RolPermiso rp ON r.Id = rp.RolId
            INNER JOIN C_Permisos p    ON rp.PermisoId = p.Id
            WHERE u.Id = @usuarioId AND u.deleted_at IS NULL AND u.Activo = 1";     
        
        var permisos = await db.GetRowsObject<PermisoCodigo>(query, parameters, false);

        return permisos.Select(p => p.NombreCodigo);
    }
}

public class PermisoCodigo
{
    public string NombreCodigo { get; set; } = string.Empty;
}