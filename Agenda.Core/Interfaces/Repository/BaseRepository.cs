using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public class BaseRepository<T> : IRepository<T>
{
    public virtual Task<IEnumerable<T>> GetAll()
        => throw new NotSupportedException($"GetAll no está implementado para {typeof(T).Name}");

    public virtual Task<T?> GetById(int id)
        => throw new NotSupportedException($"GetById no está implementado para {typeof(T).Name}");

    public virtual Task<IEnumerable<T>> FilterById(int id)
        => throw new NotSupportedException($"FilterById no está implementado para {typeof(T).Name}");

    public virtual Task<TransactionEN> Insert(T entity)
        => throw new NotSupportedException($"Insert no está implementado para {typeof(T).Name}");

    public virtual Task<TransactionEN> Update(T entity)
        => throw new NotSupportedException($"Update no está implementado para {typeof(T).Name}");

    public virtual Task<TransactionEN> Delete(int id)
        => throw new NotSupportedException($"Delete no está implementado para {typeof(T).Name}");

    public virtual Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<int> ids)
        => throw new NotSupportedException($"GetByIdsAsync no está implementado para {typeof(T).Name}");
}
