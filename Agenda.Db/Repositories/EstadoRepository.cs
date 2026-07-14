using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EstadoRepository(IDatabaseService db) : BaseRepository<Estado>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<Estado>> GetAll()
    {
        return await _db.GetRowsObject<Estado>("select idEstado,estado from C_Estados", null, false);
    }
    public override async Task<Estado?> GetById(int id)  
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<Estado>("select idEstado,estado from C_Estados where idEstado=@id", Params, false);
    }

    public override async Task<IEnumerable<Estado>> GetByIdsAsync(IEnumerable<int> ids)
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
        var sql = @$"select idEstado,estado from C_Estados where idEstado IN ({string.Join(",", placeholders)})";

        return await _db.GetRowsObject<Estado>(sql, parameters, false);
    }
}
