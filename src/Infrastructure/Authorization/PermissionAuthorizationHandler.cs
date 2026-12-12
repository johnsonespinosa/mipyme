using Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Authorization;

internal sealed class PermissionAuthorizationHandler(IServiceScopeFactory serviceScopeFactory)
    : AuthorizationHandler<PermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // 1. Usuario no autenticado → fallar (resultará en 401 Unauthorized)
        if (context.User is not { Identity.IsAuthenticated: true })
        {
            context.Fail();
            return;
        }

        // 2. Extraer userId del JWT
        Guid userId;
        try
        {
            userId = context.User.GetUserId();
        }
        catch (ApplicationException)
        {
            // JWT inválido o sin sub claim
            context.Fail();
            return;
        }

        // 3. Obtener permisos del provider
        using var scope = serviceScopeFactory.CreateScope();
        var permissionProvider = scope.ServiceProvider.GetRequiredService<IPermissionProvider>();
        var permissions = await permissionProvider.GetForUserIdAsync(userId);

        // 4. Verificar si tiene el permiso requerido
        if (permissions.Contains(requirement.Permission))
        {
            context.Succeed(requirement);
        }
        else
        {
            // Autenticado pero sin permiso → 403 Forbidden
            context.Fail();
        }
    }
}