using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IFuncionariosRepository : IRepository<Funcionario>
{
    Task<IEnumerable<Funcionario>> GetByUserId(int idUser);   
}