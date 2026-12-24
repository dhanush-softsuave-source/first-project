using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Product.Domain.Entities;

namespace MonoToMicro.Product.Infrastructure.Persistence.Configurations;

public class ProcessedEventConfiguration : IEntityTypeConfiguration<ProcessedEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.HasKey(e => e.EventId);
        builder.Property(e => e.EventType).IsRequired().HasMaxLength(150);
    }
}

public class ProductSpecConfiguration : IEntityTypeConfiguration<ProductSpec>
{
    public void Configure(EntityTypeBuilder<ProductSpec> builder)
    {
        builder.HasKey(s => new { s.CategoryId, s.SkuNumber });
        builder.Property(s => s.SkuNumber).IsRequired().HasMaxLength(50);
        builder.Property(s => s.SpecsJson).IsRequired();
        builder.Property(s => s.CompatibleVehiclesJson).IsRequired();
    }
}
