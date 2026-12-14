using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EstatusRepository(IDatabaseService db) : BaseRepository<Estatus>
{
    private readonly IDatabaseService _db = db;   
    
    public override async Task<IEnumerable<Estatus>> GetAll()
    {
        return await _db.GetRowsObject<Estatus>("select id,nombre from C_Estatus", null, false);
    }
    public override Task<Estatus?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Estatus>("select id,nombre from C_Estatus where id=@id", Params, false);
    }

    public override async Task<IEnumerable<Estatus>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return [];

        var parameters = new Dictionary<string, object>
        {
            { "@idsXml", Context.IdsXml.ToParameter(idList) }
        };
        var sql = @"select id,nombre from C_Estatus where id IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))";

        return await _db.GetRowsObject<Estatus>(sql, parameters, false);
    }
}