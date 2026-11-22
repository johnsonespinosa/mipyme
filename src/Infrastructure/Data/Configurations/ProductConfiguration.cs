using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // TODO: US-15 — implementar mapeo completo. Actualmente no-op para
        // desbloquear el arranque de la app (verificación de US-01).
        // Esta configuración se registra automáticamente vía
        // ApplyConfigurationsFromAssembly en ApplicationDbContext.OnModelCreating.
        // NO olvidar reimplementar antes de generar migraciones (US-16).
    }
}