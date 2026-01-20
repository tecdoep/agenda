using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class MunicipioRepository(IDatabaseService db) : IRepository<Municipio>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Municipio>> GetAll()
    {
        return await _db.GetRowsObject<Municipio>("select idMpio,municipio from Municipios", null, false);
    }

    public Task<Municipio?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Municipio>("select idMpio,municipio from Municipios where idMpio=@id", Params, false);
    }
    public async Task<IEnumerable<Municipio>> FilterById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idEstado", id },
        };

        return await _db.GetRowsObject<Municipio>("select idMpio,municipio from Municipios where idEstado=@idEstado", Params, false);
    }
}
