namespace Agenda.Core.Interfaces.Repository;

public interface IUnitOfWork : IDisposable
{
    IRepository<TEntity> GetRepository<TEntity>() where TEntity : class;
    IUsuarioRepository UsuarioRepository { get; }
    Task<int> CommitAsync();
    void Rollback();
}