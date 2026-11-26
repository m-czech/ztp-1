using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.Id);

        // HiLo assigns the id when the entity is added (before SaveChanges),
        // so history entries can reference it within the same transaction.
        builder.Property(p => p.Id).HasColumnName("id").UseHiLo("products_hilo");

        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.Name).IsUnique();

        builder.Property(p => p.Category).HasColumnName("category").HasConversion<string>().HasMaxLength(32);
        builder.Property(p => p.Price).HasColumnName("price").HasPrecision(18, 2);
        builder.Property(p => p.Quantity).HasColumnName("quantity");
    }
}
