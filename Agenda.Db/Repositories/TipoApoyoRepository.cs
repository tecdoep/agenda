using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class TipoApoyoRepository(IDatabaseService db) : IRepository<TipoApoyo>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<TipoApoyo>> GetAll()
    {
        return await _db.GetRowsObject<TipoApoyo>("select id,nombre from C_TipoApoyo", null, false);
    }
    public Task<TipoApoyo?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<TipoApoyo>("select id,nombre from C_TipoApoyo where id=@id", Params, false);
    }

    public async Task<TransactionEN> Insert(TipoApoyo tipoApoyo)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", tipoApoyo.Nombre },
             {"@idUser",tipoApoyo.Userid_created_at }
        };

        return await _db.ExecuteIUD("insert into C_TipoApoyo (nombre, userid_created_at) values (@nombre, @idUser)", Params,true,false);
    }

    public async Task<TransactionEN> Update(TipoApoyo tipoApoyo)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", tipoApoyo.Id },
            { "@nombre", tipoApoyo.Nombre },
            {"@idUser",tipoApoyo.Userid_updated_at }
        };

        return await _db.ExecuteIUD("update C_TipoApoyo set nombre=@nombre, userid_updated_at=@idUser where id=@id", Params,false,false);
    }

    public async Task<TransactionEN> Delete(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.ExecuteIUD("delete from C_TipoApoyo where id=@id", Params,false,false);
    }
}