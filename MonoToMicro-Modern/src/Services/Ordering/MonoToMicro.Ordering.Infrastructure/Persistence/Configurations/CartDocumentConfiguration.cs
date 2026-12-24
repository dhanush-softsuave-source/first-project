using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Ordering.Domain.Entities;

namespace MonoToMicro.Ordering.Infrastructure.Persistence.Configurations;

public class CartDocumentConfiguration : IEntityTypeConfiguration<CartDocumentEntity>
{
    public void Configure(EntityTypeBuilder<CartDocumentEntity> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasMaxLength(128);
        builder.Property(c => c.PayloadJson).IsRequired();
        builder.Property(c => c.ETag).IsRequired().HasMaxLength(64).IsConcurrencyToken();
        builder.HasIndex(c => c.ExpiresAtUtc);
    }
}
