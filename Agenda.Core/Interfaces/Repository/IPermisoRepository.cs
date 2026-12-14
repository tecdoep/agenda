namespace Agenda.Core.Interfaces.Repository;

public interface IPermisoRepository
{
    Task<IEnumerable<string>> GetCodigosPermisoPorUsuarioId(int usuarioId);
}
