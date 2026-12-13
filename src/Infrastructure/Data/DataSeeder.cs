using Application.Common.Authentication;
using Domain.Entities;
using Infrastructure.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data;

public sealed class DataSeeder(ApplicationDbContext dbContext, IPasswordHasher passwordHasher, ILogger<DataSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Iniciando seeding de datos...");

        await SeedRolesAndPermissionsAsync(cancellationToken);
        await SeedAdminUserAsync(cancellationToken);

        logger.LogInformation("Seeding de datos completado.");
    }

    private async Task SeedRolesAndPermissionsAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Verificando roles y permisos...");

        // Los roles y permisos se manejan estáticamente en RolePermissions
        // Este método documenta la intención y puede extenderse si se crea una tabla de roles/permisos
        var roles = RolePermissions.GetPermissionsForRole("Administrador");
        logger.LogInformation("Rol 'Administrador' tiene {Count} permisos configurados", roles.Count);

        await Task.CompletedTask;
    }

    private async Task SeedAdminUserAsync(CancellationToken cancellationToken)
    {
        const string adminEmail = "admin@mipyme.cu";
        const string adminRole = "Administrador";

        var existingAdmin = await dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == adminEmail, cancellationToken);

        if (existingAdmin is not null)
        {
            var isLegacyHash = existingAdmin.PasswordHash.Length == 64 
                               && !existingAdmin.PasswordHash.Contains('-');
            if (isLegacyHash)
            {
                var newHash = passwordHasher.HashPassword("Admin123!");
                existingAdmin.UpdatePasswordHash(newHash);
                await dbContext.SaveChangesAsync(cancellationToken);
                logger.LogWarning(
                    "Migrated legacy SHA-256 admin hash to PBKDF2 for '{Email}'. " +
                    "Dev DB pre-US-17 detected. Password unchanged (Admin123!).",
                    adminEmail);
            }
            return;
        }

        var admin = User.Create(adminEmail, passwordHasher.HashPassword("Admin123!"), adminRole);

        dbContext.Users.Add(admin);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Default admin user created: {Email}. Password must be changed on first login. " +
            "See README for credentials.",
            adminEmail);
    }
}