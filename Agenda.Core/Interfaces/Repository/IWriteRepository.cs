using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IWriteRepository<T>
{
    Task<TransactionEN> Insert(T entity);
    Task<TransactionEN> Update(T entity);
    Task<TransactionEN> Delete(int id);
}
