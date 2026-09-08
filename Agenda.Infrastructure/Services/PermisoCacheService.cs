using Agenda.Core.Interfaces.Repository;
using Agenda.Core.Interfaces.Service;
using Microsoft.Extensions.Caching.Memory;

namespace Agenda.Infrastructure.Services;


public class PermisoCacheService(IPermisoRepository permisoRepo, IMemoryCache cache) : IPermisoCacheService
{
    public async Task<HashSet<string>> GetUserPermissionsAsync(int usuarioId)
    {
        string cacheKey = $"permisos_usuario_{usuarioId}";

        if (!cache.TryGetValue(cacheKey, out HashSet<string>? permisos))
        {
            var listaPermisos = await permisoRepo.GetCodigosPermisoPorUsuarioId(usuarioId);

            permisos = [.. listaPermisos];

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))
                .SetSlidingExpiration(TimeSpan.FromMinutes(10));

            cache.Set(cacheKey, permisos, cacheOptions);
        }

        return permisos ?? [];
    }

    public void ClearUserCachePermissions(int usuarioId)
    {        
        string cacheKey = $"permisos_usuario_{usuarioId}";
        cache.Remove(cacheKey);
    }
}
