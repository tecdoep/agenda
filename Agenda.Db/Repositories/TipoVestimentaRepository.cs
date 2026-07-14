using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class TipoVestimentaRepository(IDatabaseService db) : BaseRepository<TipoVestimenta>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<TipoVestimenta>> GetAll()
    {
        return await _db.GetRowsObject<TipoVestimenta>("select id_vestimenta,tipo_vestimenta from TB_TIPO_VESTIMENTA", null, false);
    }

    public override async Task<TipoVestimenta?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<TipoVestimenta>($@"
            select id_vestimenta,tipo_vestimenta 
            from TB_TIPO_VESTIMENTA where id_vestimenta = @id",
        Params, false);
    }
}
