#if DEBUG
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Presentation.Api.Endpoints;

namespace Presentation.Api.Endpoints.Auth;

/// <summary>
/// ⚠️ TEMPORAL — eliminar en US-40 (R2). Este endpoint NO debe existir en staging/producción.
/// Solo disponible en Development con #if DEBUG + IsDevelopment() double-gating.
/// </summary>
internal sealed class DevAuthEndpoints : IEndpoint
{
    private static readonly (string Email, string Password, string Role)[] DevUsers =
    [
        ("admin@dev.local",     "Dev123!", "Administrador"),
        ("vendedor@dev.local",  "Dev123!", "Vendedor"),
        ("almacenero@dev.local", "Dev123!", "Almacenero"),
        ("cliente@dev.local",   "Dev123!", "Cliente")
    ];

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var env = app.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
        if (!env.IsDevelopment())
        {
            return;
        }

        var group = app.MapGroup("/api/v1/auth").WithTags("Dev Auth");

        group.MapPost("/dev-login", HandleDevLogin)
            .WithName("DevLogin")
            .WithSummary("Login de desarrollo (solo Development)")
            .WithDescription("Endpoint temporal para generar JWTs de prueba. Se eliminará en US-40 (R2).")
            .AllowAnonymous();
    }

    private static async Task<IResult> HandleDevLogin(HttpContext httpContext, IConfiguration configuration, ILogger<DevAuthEndpoints> logger, CancellationToken ct)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        
        var request = await JsonSerializer.DeserializeAsync<DevLoginRequest>(httpContext.Request.Body, options, ct);
        if (request is null)
        {
            logger.LogWarning("DevLogin: request body is null or empty");
            return Results.BadRequest();
        }

        logger.LogInformation("DevLogin attempt: email={Email}, password length={PasswordLength}", request.Email, request.Password?.Length ?? 0);

        var user = DevUsers.FirstOrDefault(u => u.Email == request.Email && u.Password == request.Password);

        if (user == default)
        {
            logger.LogWarning("DevLogin failed for email={Email}", request.Email);
            return Results.Unauthorized();
        }

        logger.LogInformation("DevLogin success for email={Email}, role={Role}", request.Email, user.Role);

        var secret = configuration["Jwt:Secret"];
        if (string.IsNullOrEmpty(secret))
        {
            return Results.Problem("JWT secret not configured", statusCode: 500);
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var userId = GetDeterministicGuid(user.Email);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };

        var expirationMinutes = configuration.GetValue<int>("Jwt:ExpirationInMinutes", 60);
        var expires = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"],
            audience: configuration["Jwt:Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return Results.Ok(new DevLoginResponse(jwt, expires));
    }

    private static Guid GetDeterministicGuid(string email)
    {
        using var md5 = MD5.Create();
        var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(email.ToLowerInvariant()));
        var guidBytes = new byte[16];
        Array.Copy(hash, guidBytes, 16);
        return new Guid(guidBytes);
    }

    private sealed class DevLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    private sealed record DevLoginResponse(string Token, DateTime Expires);
}
#endif