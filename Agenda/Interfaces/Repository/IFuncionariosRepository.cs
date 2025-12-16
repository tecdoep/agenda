using Agenda.Models;

namespace Agenda.Interfaces.Repository;

public interface IFuncionariosRepository : IRepository<Funcionario>
{    
    Task<IEnumerable<Funcionario>> GetByUserId(int idUser);
}