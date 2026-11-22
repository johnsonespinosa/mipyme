using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Infrastructure.Authentication;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal? principal)
    {
        // Try standard "sub" claim first (JWT standard)
        var userId = principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);
        
        // Fallback to ClaimTypes.NameIdentifier (some auth systems map sub to this)
        if (string.IsNullOrEmpty(userId))
        {
            userId = principal?.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        return Guid.TryParse(userId, out var parsedUserId) ?
            parsedUserId :
            throw new ApplicationException($"User id is unavailable. Claims: {string.Join(", ", principal?.Claims.Select(c => $"{c.Type}={c.Value}") ?? [])}");
    }
}