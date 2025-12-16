using Agenda.Interfaces.BD;
using Agenda.Interfaces.Repository;
using Agenda.Models;

namespace Agenda.Context;

public class FuncionariosRepository(IDatabaseService db) : IFuncionariosRepository
{
    private readonly IDatabaseService _db = db;

    public async Task<IEnumerable<Funcionario>> GetAll()
    {
        return await _db.GetRowsObject<Funcionario>("select id_funcionario, nombre_funcionario, tel_funcionario, cargo FROM TB_FUNCIONARIOS", null, false);
    }

    public async Task<IEnumerable<Funcionario>> GetByUserId(int idUser)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@idUser", idUser }
        };
        return await _db.GetRowsObject<Funcionario>(@"
        select id_funcionario, nombre_funcionario, tel_funcionario, cargo FROM TB_FUNCIONARIOS 
        where id_funcionario in((select funcionario_id from R_FuncionarioUsuario where user_id=@idUser)) ", parameters, false);

    }

    public Task<Funcionario?> GetById(int id)
    {
        throw new NotImplementedException();
    }

}
