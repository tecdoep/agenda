namespace Agenda.Core.Interfaces.Service;

public interface IPermisoCacheService
{
    Task<HashSet<string>> GetUserPermissionsAsync(int usuarioId);
    void ClearUserCachePermissions(int usuarioId);
}
