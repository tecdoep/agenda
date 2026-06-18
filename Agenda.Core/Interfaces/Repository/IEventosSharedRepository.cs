using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IEventosSharedRepository : IRepository<Evento>
{
    Task<IEnumerable<Evento>> GetByUser(string userId);

    Task<IEnumerable<Evento>> GetByUserAndDate(string userId);

    Task<TransactionEN> InsertSharedFuncionarios(int eventoId, List<int> funcionariosIds);
    Task<TransactionEN> DeleteSharedFuncionarios(int eventoId);
    Task<List<EventoFuncionario>> GetFuncionariosByIdsAsync(IEnumerable<int> eventosIds);
}