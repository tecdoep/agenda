using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class MunicipioRepository(IDatabaseService db) : IRepository<Municipio>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Municipio>> GetAll()
    {
        return await _db.GetRowsObject<Municipio>("select idMpio,municipio from Municipios", null, false);
    }

    public Task<Municipio?> GetById(int id)
    {
        throw new NotImplementedException();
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
