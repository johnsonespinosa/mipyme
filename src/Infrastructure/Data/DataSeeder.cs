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

        var existingUser = await dbContext.Users
            .FirstOrDefaultAsync(user => user.Email == adminEmail, cancellationToken);

        if (existingUser != null)
        {
            logger.LogInformation("Usuario administrador '{Email}' ya existe", adminEmail);
            return;
        }

        // Contraseña por defecto: Admin123! (debe cambiarse en producción)
        const string defaultPassword = "Admin123!";
        var passwordHash = passwordHasher.HashPassword(defaultPassword);

        var adminUser = User.Create(adminEmail, passwordHash, adminRole);

        dbContext.Users.Add(adminUser);
        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Usuario administrador creado: {Email} (contraseña por defecto: {Password})",
            adminEmail, defaultPassword);
        logger.LogWarning("⚠️ IMPORTANTE: Cambiar la contraseña por defecto del administrador en producción");
    }
}