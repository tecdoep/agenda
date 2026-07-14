using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

internal class RequerimientoRepository(IDatabaseService db) : BaseRepository<Requerimiento>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<Requerimiento>> GetAll()
    {
        return await _db.GetRowsObject<Requerimiento>("select id,nombre from C_Requerimientos", null, false);
    }
    public override Task<Requerimiento?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Requerimiento>("select id,nombre from C_Requerimientos where id=@id", Params, false);
    }
}