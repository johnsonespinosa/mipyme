#if DEBUG
using Infrastructure.Authentication;
using Infrastructure.Authorization;

namespace Presentation.Api.Endpoints.Debug;

/// <summary>
/// ⚠️ TEMPORAL — eliminar en US-40 (R2). Este endpoint NO debe existir en staging/producción.
/// Solo disponible en Development con #if DEBUG + IsDevelopment() double-gating.
/// </summary>
internal sealed class DebugEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var env = app.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        if (!env.IsDevelopment())
        {
            return;
        }

        var group = app.MapGroup("/api/v1/debug").WithTags("Debug");

        group.MapGet("/my-permissions", (HttpContext httpContext, IPermissionProvider permissionProvider, ILogger<DebugEndpoints> logger, Guid? userId = null) =>
            {
                var user = httpContext.User;
                var claims = user.Claims.Select(c => new { c.Type, c.Value }).ToList();
                logger.LogInformation("Debug endpoint - Claims: {Claims}", string.Join(", ", claims.Select(c => $"{c.Type}={c.Value}")));
                
                var currentUserId = user.GetUserId();
                var targetUserId = userId ?? currentUserId;
                
                var permissions = permissionProvider.GetForUserIdAsync(targetUserId).Result;
                return Results.Ok(new { currentUserId, targetUserId, permissions, claims });
            })
            .WithName("GetMyPermissions")
            .WithSummary("Obtiene los permisos del usuario autenticado (solo Development)")
            .RequireAuthorization();
    }
}
#endif