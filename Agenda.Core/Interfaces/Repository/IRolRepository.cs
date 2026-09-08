using Agenda.Core.Models;

namespace Agenda.Core.Interfaces.Repository;

public interface IRolRepository : IReadRepository<Rol>
{
    Task<TransactionEN> AsignarRolAUsuario(int usuarioId, int rolId);
    Task<List<Rol>> GetRolesByUserId(int usuarioId);
    Task<TransactionEN> RemoverRolDeUsuario(int usuarioId, int rolId);
}
