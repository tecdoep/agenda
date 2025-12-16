using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class TipoVestimentaRepository(IDatabaseService db) : IRepository<TipoVestimenta>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<TipoVestimenta>> GetAll()
    {
        return await _db.GetRowsObject<TipoVestimenta>("select id_vestimenta,tipo_vestimenta from TB_TIPO_VESTIMENTA", null, false);
    }

    public Task<TipoVestimenta?> GetById(int id)
    {
        throw new NotImplementedException();
    }
}
