using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

internal sealed class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovement>
{
    public void Configure(EntityTypeBuilder<InventoryMovement> builder)
    {
        builder.ToTable("inventory_movements");

        builder.HasKey(movement => movement.Id);

        builder.Property(movement => movement.InventoryId)
            .IsRequired();

        builder.Property(movement => movement.ProductId)
            .IsRequired();

        builder.Property(movement => movement.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(movement => movement.Quantity)
            .IsRequired();

        builder.Property(movement => movement.Reason)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(movement => movement.UserId)
            .IsRequired();

        builder.Property(movement => movement.CreatedAt)
            .IsRequired();

        builder.HasIndex(movement => movement.ProductId)
            .HasDatabaseName("ix_inventory_movements_product_id");

        builder.HasIndex(movement => movement.CreatedAt)
            .HasDatabaseName("ix_inventory_movements_created_at");

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(movement => movement.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
