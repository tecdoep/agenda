using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EstatusRepository(IDatabaseService db) : IRepository<Estatus>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Estatus>> GetAll()
    {
        return await _db.GetRowsObject<Estatus>("select id,nombre from C_Estatus", null, false);
    }
    public Task<Estatus?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Estatus>("select id,nombre from C_Estatus where id=@id", Params, false);
    }
    public async Task<IEnumerable<Estatus>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        var parameters = new Dictionary<string, object>();
        var placeholders = new List<string>();

        for (int i = 0; i < idList.Count; i++)
        {
            var name = $"@id{i}";
            parameters[name] = idList[i];
            placeholders.Add(name);
        }
        var sql = @$"select id,nombre from C_Estatus where id IN ({string.Join(",", placeholders)})";

        return await _db.GetRowsObject<Estatus>(sql, parameters, false);       
    }
}