using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class FuncionariosGestionRepository(IDatabaseGestionService dbGestion) : IFuncionariosGestionRepository
{
    private readonly IDatabaseGestionService _dbGestion = dbGestion;
    public async Task<IEnumerable<FuncionarioGestion>> FuncionariosGestion()
    {

        return await _dbGestion.GetRowsObject<FuncionarioGestion>($@"
        SELECT fun.IdFun, fun.IDOrgano, fun.Funcionario, fun.Cargo
        FROM C_Funcionarios as fun
        inner join C_Organos on C_Organos.idOrgano=fun.idOrgano
        WHERE (C_Organos.IDPadre = 22) AND (fun.activo = 1) order by fun.Funcionario
        ", null, false);
    }
}

