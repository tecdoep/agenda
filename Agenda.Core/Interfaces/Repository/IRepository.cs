namespace Agenda.Core.Interfaces.Repository;

public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T>
{
    Task<IEnumerable<T>> FilterById(int id);
    Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<int> ids);
}