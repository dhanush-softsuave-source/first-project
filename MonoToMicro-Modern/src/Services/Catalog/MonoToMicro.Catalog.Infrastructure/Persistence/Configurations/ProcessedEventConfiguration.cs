using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Catalog.Domain.Entities;

namespace MonoToMicro.Catalog.Infrastructure.Persistence.Configurations;

public class ProcessedEventConfiguration : IEntityTypeConfiguration<ProcessedEvent>
{
    public void Configure(EntityTypeBuilder<ProcessedEvent> builder)
    {
        builder.HasKey(e => e.EventId);
        builder.Property(e => e.EventType).IsRequired().HasMaxLength(150);
    }
}
