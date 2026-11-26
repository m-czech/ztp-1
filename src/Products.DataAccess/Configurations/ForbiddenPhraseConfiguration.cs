using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Configurations;

internal sealed class ForbiddenPhraseConfiguration : IEntityTypeConfiguration<ForbiddenPhrase>
{
    public void Configure(EntityTypeBuilder<ForbiddenPhrase> builder)
    {
        builder.ToTable("forbidden_phrases");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).HasColumnName("id");
        builder.Property(f => f.Phrase).HasColumnName("phrase").HasMaxLength(50).IsRequired();
        builder.HasIndex(f => f.Phrase).IsUnique();
    }
}
