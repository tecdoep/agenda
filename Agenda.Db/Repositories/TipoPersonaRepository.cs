using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class TipoPersonaRepository(IDatabaseService db) : BaseRepository<TipoPersona>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<TipoPersona>> GetAll()
    {
        return await _db.GetRowsObject<TipoPersona>("select id,nombre from C_TipoPersona", null, false);
    }
    public override Task<TipoPersona?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<TipoPersona>("select id,nombre from C_TipoPersona where id=@id", Params, false);
    }
    public override async Task<TransactionEN> Insert(TipoPersona tipoPersona)
    {
        var Params = new Dictionary<string, object>
        {
            { "@nombre", tipoPersona.Nombre },
            { "@userid_created_at", tipoPersona.Userid_created_at }
        };

        return await _db.ExecuteIUD("insert into C_TipoPersona (nombre, userid_created_at) values (@nombre, @userid_created_at)", Params, false, false);
    }

    public override async Task<TransactionEN> Update(TipoPersona tipoPersona)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", tipoPersona.Id },
            { "@nombre", tipoPersona.Nombre },
            { "@userid_updated_at", tipoPersona.Userid_updated_at }
        };

        return await _db.ExecuteIUD("update C_TipoPersona set nombre=@nombre, userid_updated_at=@userid_updated_at where id=@id", Params, false, false);
    }

    public override async Task<TransactionEN> Delete(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.ExecuteIUD("delete from C_TipoPersona where id=@id", Params, false, false);
    }
}