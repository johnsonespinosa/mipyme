using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

internal sealed class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("inventories");

        builder.HasKey(inventory => inventory.Id);

        builder.Property(inventory => inventory.ProductId)
            .IsRequired();

        builder.HasIndex(inventory => inventory.ProductId)
            .IsUnique()
            .HasDatabaseName("ix_inventories_product_id");

        builder.Property(inventory => inventory.Available)
            .IsRequired();

        builder.Property(inventory => inventory.Reserved)
            .IsRequired();

        builder.Property(inventory => inventory.Minimum)
            .IsRequired();

        builder.Property(inventory => inventory.CreatedAt)
            .IsRequired();

        builder.Property(inventory => inventory.UpdatedAt)
            .IsRequired(false);

        builder.HasOne<Product>()
            .WithOne(product => product.Inventory)
            .HasForeignKey<Inventory>(inventory => inventory.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
