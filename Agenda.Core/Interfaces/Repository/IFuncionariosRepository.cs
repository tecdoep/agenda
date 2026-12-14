using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IFuncionariosRepository : IReadRepository<Funcionario>
{
    Task<IEnumerable<Funcionario>> GetByUserId(int idUser);
    Task<IEnumerable<Funcionario>> GetByIdsAsync(IEnumerable<int> ids);
}