using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Service;

public interface IEventoRelationshipLoader
{
    Task LoadRelationshipsAsync(Evento evento);
    Task<List<Evento>> LoadRelationshipsBatchAsync(List<Evento> eventos);
    Task<Estatus?> LoadEstatusSeguimientoAsync(int eventoId);
}
