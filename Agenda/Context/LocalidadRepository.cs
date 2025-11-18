using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class LocalidadRepository(IDatabaseService db) : IRepository<Localidad>
{
    private readonly IDatabaseService _db = db;
    public async Task<IEnumerable<Localidad>> GetAll()
    {
        return await _db.GetRowsObject<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades", null, false);
    }

    public async Task<IEnumerable<Localidad>> FilterById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@idMpio", id },
        };

        return await _db.GetRowsObject<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades where IdMunicipio=@idMpio", Params, false);
    }

    public async Task<Localidad?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return await _db.GetRow<Localidad>("select IdLocalidad,CveLoc,NomLoc from C_Localidades where IdLocalidad=@id", Params, false);
    }
}