using Agenda.Core.Interfaces.Service;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace Agenda.Security;

public record PermisoRequerimiento(string NombrePermiso) : IAuthorizationRequirement;

public class PermisoAuthorizationHandler(IPermisoCacheService permissionCacheService) : AuthorizationHandler<PermisoRequerimiento>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermisoRequerimiento requirement)
    {        
        //var usuarioIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        var usuarioIdClaim = context.User.FindFirst("id");
        if (usuarioIdClaim is null || !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
        {
            return; 
        }
        
        var permisos = await permissionCacheService.GetUserPermissionsAsync(usuarioId);
        
        if (permisos.Contains(requirement.NombrePermiso))
        {
            context.Succeed(requirement); 
        }
    }
}