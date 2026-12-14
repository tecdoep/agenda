using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class MunicipioRepository(IDatabaseService db) : BaseRepository<Municipio>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<Municipio>> GetAll()
    {
        return await _db.GetRowsObject<Municipio>("select idMpio,municipio from Municipios", null, false);
    }

    public override Task<Municipio?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Municipio>("select idMpio,municipio from Municipios where idMpio=@id", Params, false);
    }
    public override async Task<IEnumerable<Municipio>> FilterById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idEstado", id },
        };

        return await _db.GetRowsObject<Municipio>("select idMpio,municipio from Municipios where idEstado=@idEstado", Params, false);
    }

    public override async Task<IEnumerable<Municipio>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return [];

        var parameters = new Dictionary<string, object>
        {
            { "@idsXml", Context.IdsXml.ToParameter(idList) }
        };
        var sql = @"select idMpio,municipio from Municipios where idMpio IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))";

        return await _db.GetRowsObject<Municipio>(sql, parameters, false);        
    }
}
