using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductInventory.Domain.Entities;

namespace ProductInventory.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", table =>
        {
            table.HasCheckConstraint("ck_products_product_amount_non_negative", "product_amount >= 0");
            table.HasCheckConstraint("ck_products_product_price_non_negative", "product_price >= 0");
        });

        builder.HasKey(p => p.IdProduct);

        builder.Property(p => p.IdProduct)
            .HasColumnName("id_product")
            .ValueGeneratedNever();

        builder.Property(p => p.ProductName)
            .HasColumnName("product_name")
            .HasMaxLength(Product.MaxProductNameLength)
            .IsRequired();

        builder.Property(p => p.ProductAmount)
            .HasColumnName("product_amount")
            .IsRequired();

        builder.Property(p => p.ProductPrice)
            .HasColumnName("product_price")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(p => p.ProductName)
            .HasDatabaseName("ix_products_product_name");
    }
}
