using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Configurations;

internal sealed class ProductHistoryEntryConfiguration : IEntityTypeConfiguration<ProductHistoryEntry>
{
    public void Configure(EntityTypeBuilder<ProductHistoryEntry> builder)
    {
        builder.ToTable("product_history");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasColumnName("id");
        builder.Property(h => h.ProductId).HasColumnName("product_id");
        builder.HasIndex(h => h.ProductId);
        builder.Property(h => h.ChangeType).HasColumnName("change_type").HasConversion<string>().HasMaxLength(16);
        builder.Property(h => h.PropertyName).HasColumnName("property_name").HasMaxLength(64);
        builder.Property(h => h.OldValue).HasColumnName("old_value");
        builder.Property(h => h.NewValue).HasColumnName("new_value");
        builder.Property(h => h.ChangedAt).HasColumnName("changed_at");
    }
}
