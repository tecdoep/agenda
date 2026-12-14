namespace Agenda.Core.Interfaces.Repository;

public interface IReadRepository<T>
{
    Task<IEnumerable<T>> GetAll();  
    Task<T?> GetById(int id);    
}
