using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EstadoRepository(IDatabaseService db) : IEstadoRepository
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Estado>> GetAll()
    {
        return await _db.GetRowsObject<Estado>("select idEstado,estado from C_Estados", null, false);
    }
    public async Task<Estado?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<Estado>("select idEstado,estado from C_Estados where idEstado=@id", Params, false);
    }

    public async Task<IEnumerable<Estado>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.Distinct().ToList();
        if (idList.Count == 0) return [];

        var parameters = new Dictionary<string, object>
        {
            { "@idsXml", Context.IdsXml.ToParameter(idList) }
        };
        var sql = @"select idEstado,estado from C_Estados where idEstado IN (SELECT T.c.value('.', 'int') FROM (VALUES (CAST(@idsXml AS XML))) v(x) CROSS APPLY v.x.nodes('/r/i') T(c))";

        return await _db.GetRowsObject<Estado>(sql, parameters, false);
    }
}
