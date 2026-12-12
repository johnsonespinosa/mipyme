using Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Authorization;

public sealed class PermissionProvider(IHttpContextAccessor httpContextAccessor, ILogger<PermissionProvider> logger) : IPermissionProvider
{
    private const string PermissionsCacheKey = "PermissionProvider.Permissions";

    /// <summary>
    /// Obtiene los permisos para el usuario especificado.
    /// El <paramref name="userId"/> debe coincidir con el 'sub' del JWT actual; en caso contrario, retorna vacío por seguridad.
    /// </summary>
    /// <remarks>
    /// TODO (R2): Cambiar la fuente de roles de claims JWT a UserManager.GetRolesAsync cuando se implemente Identity (US-40).
    /// </remarks>
    public async Task<IReadOnlyList<string>> GetForUserIdAsync(Guid userId)
    {
        var httpContext = httpContextAccessor.HttpContext;
        var currentUserId = httpContext?.User.GetUserId();

        if (currentUserId != userId)
        {
            logger.LogWarning(
                "PermissionProvider called for {RequestedUserId} but current user is {CurrentUserId}. Returning empty.",
                userId, currentUserId);
            return Array.Empty<string>();
        }

        if (httpContext?.Items.TryGetValue(PermissionsCacheKey, out var cached) is true
            && cached is IReadOnlyList<string> permissions)
        {
            return permissions;
        }

        var roles = httpContext?.User.FindAll(System.Security.Claims.ClaimTypes.Role).Select(c => c.Value).ToArray() ?? [];
        var result = RolePermissions.GetAllPermissionsForRoles(roles);

        if (httpContext != null)
        {
            httpContext.Items[PermissionsCacheKey] = result;
        }

        return result;
    }
}