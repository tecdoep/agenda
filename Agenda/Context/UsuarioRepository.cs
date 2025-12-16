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
        return await _db.GetRowsObject<Usuario>(@"
        select Id,NombreUsuario,Login,Activo,FechaAlta,rol,email,
        STUFF((
            SELECT ',' + CAST(fu.funcionario_id AS varchar(255))
            FROM R_FuncionarioUsuario fu	       
            WHERE fu.user_id = C_Usuarios.Id
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS funcionarios,
        STUFF((
            SELECT ',' + CAST(TB_FUNCIONARIOS.nombre_funcionario AS varchar(255))
            FROM R_FuncionarioUsuario fu
	        inner join TB_FUNCIONARIOS on TB_FUNCIONARIOS.id_funcionario=fu.funcionario_id
            WHERE fu.user_id = C_Usuarios.Id
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS funcionariosNombres  
        from C_Usuarios
        ", null, false);
    }

    public async Task<Usuario> GetByUserName(string _username)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", _username },
        };

        return await _db.GetRow<Usuario>("getLogin", Params, true);

    }

    public async Task<TransactionEN> InsertUser(Usuario _usuario)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", _usuario.Login },
            { "@password", HashPassword(_usuario.Contraseña!)  },
            { "@nombre", _usuario.NombreUsuario },
            { "@email", _usuario.email },
            { "@rol", _usuario.rol},
            { "@activo", _usuario.Activo },
        };

        var userInserted = await _db.ExecuteIUD(@"
        insert into C_Usuarios (NombreUsuario,Login,Contraseña,email,rol,Activo,FechaAlta)
        values(@nombre,@username,@password,@email,@rol,@activo,GETDATE());
        SELECT SCOPE_IDENTITY() AS Id;", Params, true, false);
        if (userInserted.Success)
        {
            if (_usuario.funcionarios != null && _usuario.funcionarios.Length > 0)
            {
                var funcionariosValidados = _usuario.funcionarios
                    .Where(id => int.TryParse(id, out var num) && num > 0)
                    .ToList();

                if (funcionariosValidados.Count > 0)
                {
                    var paramsInsert = new Dictionary<string, object>
                    {
                        { "@user_id", userInserted.Id }
                    };

                    var query = $@"
                        INSERT INTO R_FuncionarioUsuario (user_id, funcionario_id) 
                        SELECT @user_id, TB_FUNCIONARIOS.id_funcionario 
                        FROM TB_FUNCIONARIOS 
                        WHERE id_funcionario IN ({string.Join(",", funcionariosValidados)})";

                    await _db.ExecuteIUD(query, paramsInsert, false, false);
                }
            }
        }

        return userInserted;
    }

    public async Task<TransactionEN> UpdateUser(Usuario _usuario, Usuario _usuarioExist)
    {
        var Params = new Dictionary<string, object>
        {
            { "@username", _usuario.Login },
            { "@password", string.IsNullOrEmpty(_usuario.Contraseña) ?  string.Empty : HashPassword(_usuario.Contraseña)  },
            { "@nombre", _usuario.NombreUsuario },
            { "@email", _usuario.email },
            { "@rol", _usuario.rol},
            { "@activo", _usuario.Activo},
            { "@id", _usuarioExist.id! },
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

        var usuarioFuncsOrdenados = _usuario.funcionarios.OrderBy(x => x).ToList();
        var existFuncsOrdenados = _usuarioExist.funcionarios.OrderBy(x => x).ToList();
        bool sonIguales = usuarioFuncsOrdenados.SequenceEqual(existFuncsOrdenados);

        if (!sonIguales)
        {
            await _db.ExecuteIUD("delete from R_FuncionarioUsuario where user_id=@id", new Dictionary<string, object> { { "@id", _usuarioExist.id! } }, false, false);
            if (_usuario.funcionarios != null && _usuario.funcionarios.Length > 0)
            {
                var funcionariosValidados = _usuario.funcionarios
                    .Where(id => int.TryParse(id, out var num) && num > 0)
                    .ToList();

                if (funcionariosValidados.Count > 0)
                {
                    var paramsUpdate = new Dictionary<string, object>
                    {
                        { "@user_id", _usuarioExist.id! }
                    };

                    var query = $@"
                        INSERT INTO R_FuncionarioUsuario (user_id, funcionario_id) 
                        SELECT @user_id, TB_FUNCIONARIOS.id_funcionario 
                        FROM TB_FUNCIONARIOS 
                        WHERE id_funcionario IN ({string.Join(",", funcionariosValidados)})";

                    await _db.ExecuteIUD(query, paramsUpdate, false, false);
                }
            }
        }

        return updateUser;
    }

    private static string HashPassword(string _password)
    {
        return BCrypt.Net.BCrypt.HashPassword(_password);
    }

    public async Task<Usuario> GetById(int _id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", _id },
        };

        return await _db.GetRow<Usuario>(@"
        select Id,NombreUsuario,Login,Activo,FechaAlta,email,
 STUFF((
            SELECT ',' + CAST(fu.funcionario_id AS varchar(255))
            FROM R_FuncionarioUsuario fu	       
            WHERE fu.user_id = C_Usuarios.Id
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS funcionarios,
        STUFF((
            SELECT ',' + CAST(TB_FUNCIONARIOS.nombre_funcionario AS varchar(255))
            FROM R_FuncionarioUsuario fu
	        inner join TB_FUNCIONARIOS on TB_FUNCIONARIOS.id_funcionario=fu.funcionario_id
            WHERE fu.user_id = C_Usuarios.Id
        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 1, '') AS funcionariosNombres  
        from C_Usuarios where Id=@id
        ", Params, false);
    }

    public async Task<TransactionEN> UpdateProfile(int _userId, UserProfile _perfil)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", _userId },
            { "@nombre", _perfil.NombreUsuario },
            { "@email", _perfil.email },
            {"@password", string.IsNullOrEmpty(_perfil.Password) ?  string.Empty : HashPassword(_perfil.Password)  }
        };

        return await _db.ExecuteIUD(@"
            UPDATE C_Usuarios 
            SET NombreUsuario = @nombre,
                email = @email,                
                Contraseña=(case when @password='' then Contraseña else @password end)
            WHERE Id = @id",
            Params, false, false);
    }
}