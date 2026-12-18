using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Catalog.Domain.Entities;

namespace MonoToMicro.Catalog.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);

        builder.HasData(
            new Category { Id = 1, Name = "Brakes", Description = "Brakes & Rotors" },
            new Category { Id = 2, Name = "Lighting", Description = "Headlights & Bulbs" },
            new Category { Id = 3, Name = "Wheels & Tires", Description = "Rims, Wheels, and Tires" },
            new Category { Id = 4, Name = "Batteries", Description = "Car Batteries & Cables" },
            new Category { Id = 5, Name = "Oil", Description = "Motor Oils & Filters" }
        );
    }
}
