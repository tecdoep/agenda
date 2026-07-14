using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Models;
using Agenda.Db.Interfaces.DB;

namespace Agenda.Db.Repositories;

public class FuncionariosRepository(IDatabaseService db) : BaseRepository<Funcionario>, IFuncionariosRepository
{
    private readonly IDatabaseService _db = db;

    public override async Task<IEnumerable<Funcionario>> GetAll()
    {
        return await _db.GetRowsObject<Funcionario>("SELECT f.id_funcionario AS IdFuncionario,f.nombre_funcionario AS NombreFuncionario,f.tel_funcionario AS TelFuncionario,f.cargo AS Cargo FROM TB_FUNCIONARIOS f", null, false);
    }

    public async Task<IEnumerable<Funcionario>> GetByUserId(int idUser)
    {
        var parameters = new Dictionary<string, object>
        {
            { "@idUser", idUser }
        };
        return await _db.GetRowsObject<Funcionario>(@"select f.id_funcionario AS IdFuncionario,f.nombre_funcionario AS NombreFuncionario,f.tel_funcionario AS TelFuncionario,f.cargo AS Cargo FROM TB_FUNCIONARIOS f
        where f.id_funcionario in((select funcionario_id from R_FuncionarioUsuario where user_id=@idUser)) ", parameters, false);

    }

    public override Task<Funcionario?> GetById(int id)
    {
        var Params = new Dictionary<string, object>
        {
            { "@id", id },
        };

        return _db.GetRow<Funcionario>("SELECT f.id_funcionario AS IdFuncionario,f.nombre_funcionario AS NombreFuncionario,f.tel_funcionario AS TelFuncionario,f.cargo AS Cargo FROM TB_FUNCIONARIOS f WHERE f.id_funcionario=@id", Params, false);
    }

    public override async Task<IEnumerable<Funcionario>> GetByIdsAsync(IEnumerable<int> ids)
    {
        var idList = ids.ToList();
        var parameters = new Dictionary<string, object>();
        var placeholders = new List<string>();

        for (int i = 0; i < idList.Count; i++)
        {
            var name = $"@id{i}";
            parameters[name] = idList[i];
            placeholders.Add(name);
        }
        var sql = @$"select f.id_funcionario AS IdFuncionario, f.nombre_funcionario AS NombreFuncionario, f.tel_funcionario AS TelFuncionario, f.cargo AS Cargo from TB_FUNCIONARIOS f 
                    where f.id_funcionario IN ({string.Join(",", placeholders)})";

        return await _db.GetRowsObject<Funcionario>(sql, parameters, false);
    }

    

}
