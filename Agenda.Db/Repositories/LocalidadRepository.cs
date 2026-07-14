using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class LocalidadRepository(IDatabaseService db) : BaseRepository<Localidad>
{
    private readonly IDatabaseService _db = db;
    public override async Task<IEnumerable<Localidad>> GetAll()
    {
        return await _db.GetRowsObject<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades", null, false);
    }

    public override async Task<IEnumerable<Localidad>> FilterById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idMpio", id },
        };

        return await _db.GetRowsObject<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades where IdMunicipio=@idMpio", Params, false);
    }

    public override async Task<Localidad?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades where IdLocalidad=@id", Params, false);
    }
}