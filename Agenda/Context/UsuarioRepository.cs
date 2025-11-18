using Agenda.Dtos;
using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;


public class UsuarioRepository(IDatabaseService db) : IUsuarioRepository
{
    private readonly IDatabaseService _db = db;

    public async Task<IEnumerable<Usuario>> GetAll()
    {
        return await _db.GetRowsObject<Usuario>("select id,usuario,nombre,correo,telefono,rol_id,especialidad_id from C_Usuario", null, false);
    }

    public async Task<Usuario> GetById(int id)
    {
        throw new System.NotImplementedException();
    }
    public async Task<Usuario> GetByUserName(string username)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", username },
        };

        return await _db.GetRow<Usuario>("getLogin", Params, true);

    }

    public async Task<TransactionEN> InsertUser(UsuarioRegistro _usuario)
    {
        var Params = new Dictionary<string, object>
        {
            { "@user", _usuario.usuario },
            { "@password", HashPassword(_usuario.password) },
            { "@nombre", _usuario.nombre },
            { "@correo", _usuario.correo },
            { "@telefono", _usuario.telefono },
            { "@rol_id", _usuario.rol_id},
        };

        return await _db.ExecuteIUD("insertUser", Params, true, true);
    }

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }
}