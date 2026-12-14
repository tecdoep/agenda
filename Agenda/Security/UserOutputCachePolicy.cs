using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Primitives;

namespace Agenda.Security;

/// <summary>
/// Política de caché de salida por usuario autenticado.
/// La política por defecto de ASP.NET Core NO cachea respuestas de peticiones
/// autenticadas; esta sí, variando la clave por el claim "id" del JWT.
/// Requiere UseAuthentication y UseAuthorization antes de UseOutputCache.
/// </summary>
public sealed class UserOutputCachePolicy : IOutputCachePolicy
{
    public static readonly UserOutputCachePolicy Instance = new();

    private UserOutputCachePolicy()
    {
    }

    ValueTask IOutputCachePolicy.CacheRequestAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        var method = context.HttpContext.Request.Method;
        var isCacheableMethod = HttpMethods.IsGet(method) || HttpMethods.IsHead(method);

        context.EnableOutputCaching = true;
        context.AllowCacheLookup = isCacheableMethod;
        context.AllowCacheStorage = isCacheableMethod;
        context.AllowLocking = true;

        var userId = context.HttpContext.User.FindFirst("id")?.Value ?? "anon";
        context.CacheVaryByRules.VaryByValues["userId"] = userId;

        return ValueTask.CompletedTask;
    }

    ValueTask IOutputCachePolicy.ServeFromCacheAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        return ValueTask.CompletedTask;
    }

    ValueTask IOutputCachePolicy.ServeResponseAsync(OutputCacheContext context, CancellationToken cancellationToken)
    {
        var response = context.HttpContext.Response;

        if (response.StatusCode != StatusCodes.Status200OK || !StringValues.IsNullOrEmpty(response.Headers.SetCookie))
        {
            context.AllowCacheStorage = false;
        }

        return ValueTask.CompletedTask;
    }
}
