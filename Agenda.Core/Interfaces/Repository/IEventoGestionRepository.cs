using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IEventoGestionRepository
{
    Task<List<EventoGestion>> GetFuncionariosByEvent(int eventId);

    Task<List<int>> SetAgendaGestion(Evento evento);

    Task<TransactionEN> SetFuncionariosGestion(int eventoId, List<int> funcionariosIds, List<int> agendaGestionIds);

    Task<TransactionEN> DeleteFuncionariosByEvent(int eventoId);

    Task DeleteAgendaGestion(List<int?> agendaIds);
    Task<List<EventoGestion>> GetGestionByEvent(int id_evento);
    Task<List<EventoGestion>> GetGestionByEventsAsync(IEnumerable<int> eventosIds);
}