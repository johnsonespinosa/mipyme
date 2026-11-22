using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        // TODO: US-15 — implementar mapeo completo. Actualmente no-op para
        // desbloquear el arranque de la app (verificación de US-01).
        // Esta configuración se registra automáticamente vía
        // ApplyConfigurationsFromAssembly en ApplicationDbContext.OnModelCreating.
        // NO olvidar reimplementar antes de generar migraciones (US-16).
    }
}