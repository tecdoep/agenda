using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IEventosSharedRepository : IRepository<Evento>
{
    Task<IEnumerable<Evento>> GetByUser(string userId);

    Task<IEnumerable<Evento>> GetByUserAndDate(string userId);
}