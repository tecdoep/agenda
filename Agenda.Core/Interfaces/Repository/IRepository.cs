using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IRepository<T>
{
    Task<IEnumerable<T>> GetAll();
    Task<IEnumerable<T>> FilterById(int id) => throw new NotImplementedException("FilterById no está implementado");
    Task<T?> GetById(int id);
    Task<TransactionEN> Insert(T entity) => throw new NotImplementedException("GetById no está implementado");
    Task<TransactionEN> Update(T entity) => throw new NotImplementedException("GetById no está implementado");
    Task<TransactionEN> Delete(int id) => throw new NotImplementedException("GetById no está implementado");
    Task<IEnumerable<T>> GetByIdsAsync(IEnumerable<int> ids)
    => throw new NotImplementedException("GetByIdsAsync not implemented");
}