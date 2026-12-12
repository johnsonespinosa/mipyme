using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(product => product.Description)
            .HasMaxLength(2000);

        builder.Property(product => product.CreatedAt)
            .IsRequired();

        builder.Property(product => product.UpdatedAt)
            .IsRequired(false);

        // Owned Entity: Sku
        builder.OwnsOne(product => product.Sku, skuBuilder =>
        {
            skuBuilder.Property(sku => sku.Value)
                .HasColumnName("sku")
                .IsRequired()
                .HasMaxLength(50);

            skuBuilder.HasIndex(sku => sku.Value)
                .IsUnique();
        });

        // Owned Entity: Money (Price)
        builder.OwnsOne(product => product.Price, priceBuilder =>
        {
            priceBuilder.Property(money => money.Value)
                .HasColumnName("price")
                .HasPrecision(18, 2)
                .IsRequired();
        });

        // Relationship with Category
        builder.HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship with Inventory (1-1 optional)
        builder.HasOne(product => product.Inventory)
            .WithOne()
            .HasForeignKey<Inventory>(inventory => inventory.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}