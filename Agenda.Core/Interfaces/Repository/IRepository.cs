using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IRepository<T>
{
    Task<IEnumerable<T>> GetAll();
    Task<IEnumerable<T>> FilterById(int id);
    Task<T?> GetById(int id);
    Task<TransactionEN> Insert(T entity);
    Task<TransactionEN> Update(T entity);
    Task<TransactionEN> Delete(int id);
    Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<int> ids);
}