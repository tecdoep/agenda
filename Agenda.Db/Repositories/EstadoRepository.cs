using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class EstadoRepository(IDatabaseService db) : IRepository<Estado>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Estado>> GetAll()
    {
        return await _db.GetRowsObject<Estado>("select idEstado,estado from C_Estados", null, false);
    }
    public Task<Estado?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Estado>("select idEstado,estado from C_Estados where idEstado=@id", Params, false);
    }
}
