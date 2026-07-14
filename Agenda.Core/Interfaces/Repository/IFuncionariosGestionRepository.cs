using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IFuncionariosGestionRepository
{
    Task<IEnumerable<FuncionarioGestion>> FuncionariosGestion();
}
