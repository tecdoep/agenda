using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class EstadoRepository(IDatabaseService db) : IRepository<Estado>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Estado>> GetAll()
    {
        return await _db.GetRowsObject<Estado>("select idEstado,estado from C_Estados", null, false);
    }  
    public Task<Estado?> GetById(int id)
    {
        throw new NotImplementedException();
    }
}
