using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Product.Domain.Entities;

namespace MonoToMicro.Product.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.HasIndex(c => c.Name).IsUnique();

        builder.HasData(
            new Category { Id = 1, Name = "Brakes", Description = "Brake pads, rotors, calipers, and hardware kits." },
            new Category { Id = 2, Name = "Lighting", Description = "Headlights, tail lights, fog lamps, and LED bulbs." },
            new Category { Id = 3, Name = "Wheels & Tires", Description = "All-season tires, alloy rims, and TPMS sensors." },
            new Category { Id = 4, Name = "Batteries", Description = "Automotive batteries, terminals, and jumper cables." },
            new Category { Id = 5, Name = "Oil", Description = "Synthetic and conventional motor oils and fluids." },
            new Category { Id = 6, Name = "Filters", Description = "Oil, air, cabin, and fuel replacement filters." },
            new Category { Id = 7, Name = "Suspension & Steering", Description = "Shocks, struts, control arms, and tie rods." },
            new Category { Id = 8, Name = "Electrical & Ignition", Description = "Spark plugs, ignition coils, alternators, and fuses." }
        );
    }
}
