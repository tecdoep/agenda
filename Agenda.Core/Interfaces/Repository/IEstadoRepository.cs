using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IEstadoRepository : IReadRepository<Estado>
{
    Task<IEnumerable<Estado>> GetByIdsAsync(IEnumerable<int> ids);
}
