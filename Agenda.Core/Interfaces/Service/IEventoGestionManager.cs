using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

public interface IEventoGestionManager
{
    Task ActualizarFuncionariosGestionAsync(Evento evento, List<int> nuevosFuncionariosIds);
    Task<IEnumerable<FuncionarioGestion>> ObtenerFuncionariosGestionAsync();
}
