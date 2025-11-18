using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class FuncionariosRepository(IDatabaseService db) : IRepository<Funcionario>
{
    private readonly IDatabaseService _db = db;

    public async Task<IEnumerable<Funcionario>> GetAll()
    {
        return await _db.GetRowsObject<Funcionario>("select id_funcionario, nombre_funcionario, tel_funcionario, cargo FROM       TB_FUNCIONARIOS", null, false);
    }

    public Task<Funcionario?> GetById(int id)
    {
        throw new NotImplementedException();
    }
}
