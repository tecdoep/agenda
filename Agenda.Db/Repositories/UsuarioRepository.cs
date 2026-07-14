using Agenda.Core.Dtos.Usuario;
using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class UsuarioRepository(IDatabaseService db) : BaseRepository<Usuario>, IUsuarioRepository
{
    private readonly IDatabaseService _db = db;

    public override async Task<IEnumerable<Usuario>> GetAll()
    {
        var usuarios = await _db.GetRowsObject<Usuario>(@"select Id,NombreUsuario,Login,Activo,FechaAlta,rol,email from C_Usuarios where deleted_at is null", null, false);

        return usuarios;
    }

    public async Task<Usuario?> GetByUserName(string username)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", username },
        };

        return await _db.GetRow<Usuario>("getLogin", Params, true);

    }

    public async Task<TransactionEN> InsertUser(Usuario usuario)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", usuario.Login },
            { "@password", HashPassword(usuario.Contraseña!)  },
            { "@nombre", usuario.NombreUsuario },
            { "@email", usuario.email },
            { "@rol", usuario.rol},
            { "@activo", usuario.Activo },
        };

        var userInserted = await _db.ExecuteIUD(@"
        insert into C_Usuarios (NombreUsuario,Login,Contraseña,email,rol,Activo,FechaAlta)
        values(@nombre,@username,@password,@email,@rol,@activo,GETDATE());
        SELECT SCOPE_IDENTITY() AS Id;", Params, true, false);

        return userInserted;
    }

    public async Task<TransactionEN> UpdateUser(Usuario usuario, Usuario usuarioExist)
    {

        var Params = new Dictionary<string, object>
        {
            { "@username", usuario.Login },
            { "@password", string.IsNullOrEmpty(usuario.Contraseña) ?  string.Empty : HashPassword(usuario.Contraseña)  },
            { "@nombre", usuario.NombreUsuario },
            { "@email", usuario.email },
            { "@rol", usuario.rol},
            { "@activo", usuario.Activo},
            { "@id", usuarioExist.id! },
        };
        var updateUser = await _db.ExecuteIUD(@"
        update C_Usuarios 
        set NombreUsuario=@nombre,
            Login=@username,
            Contraseña=(case when @password='' then Contraseña else @password end),
            email=@email,
            rol=@rol,
            Activo=@activo
        where Id=@id", Params, false, false);

        return updateUser;
    }

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public override async Task<Usuario?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        var usuario = await _db.GetRow<Usuario>($@"select Id,NombreUsuario,Login,Activo,FechaAlta,email from C_Usuarios where Id=@id;", Params, false);

        return usuario;

    }

    public async Task<TransactionEN> UpdateProfile(int userId, UserProfile perfil)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", userId },
            { "@nombre", perfil.NombreUsuario },
            { "@email", perfil.email },
            {"@password", string.IsNullOrEmpty(perfil.Password) ?  string.Empty : HashPassword(perfil.Password)  }
        };

        return await _db.ExecuteIUD(@"
            UPDATE C_Usuarios 
            SET NombreUsuario = @nombre,
                email = @email,                
                Contraseña=(case when @password='' then Contraseña else @password end)
            WHERE Id = @id",
            Params, false, false);
    }

    public async Task<bool> ExisteLogin(string login, int? excludeUserId = null)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@login", login }
        };

        string query = "SELECT COUNT(1) as Id FROM C_Usuarios WHERE Login = @login";

        if (excludeUserId.HasValue)
        {
            query += " AND Id != @excludeUserId";
            parameters.Add("@excludeUserId", excludeUserId.Value);
        }

        var result = await _db.ExecuteIUD(query, parameters, true, false);
        return result.Id > 0;
    }

    public bool ValidLoginPassword(string currentPasswod, string savedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(currentPasswod, savedPassword);
    }

    public async Task<TransactionEN> DeleteUser(int userId)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", userId },
        };
        return await _db.ExecuteIUD(@"
            UPDATE C_Usuarios 
            SET deleted_at = GETDATE()
            WHERE Id = @id",
            Params, false, false);
    }
}