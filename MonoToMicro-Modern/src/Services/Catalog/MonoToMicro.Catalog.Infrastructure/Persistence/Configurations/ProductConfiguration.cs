using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Catalog.Domain.Entities;

namespace MonoToMicro.Catalog.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.SkuNumber).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.SalePrice).HasPrecision(18, 2);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId);

        builder.HasData(
            new Product { Id = 1, SkuNumber = "LIG-0001", Title = "Halogen Headlights (2 Pack)", Price = 38.99m, SalePrice = 38.99m, Description = "Universal fitting halogen headlights.", Inventory = 25, CategoryId = 2, ImageBlobName = "product_lighting_headlight.jpg" },
            new Product { Id = 2, SkuNumber = "LIG-0002", Title = "Bugeye Headlights", Price = 48.99m, SalePrice = 48.99m, Description = "Bugeye slot halogen headlights.", Inventory = 15, CategoryId = 2, ImageBlobName = "product_lighting_bugeye-headlight.jpg" },
            new Product { Id = 3, SkuNumber = "BRK-0001", Title = "Disc Brake Calipers", Price = 89.99m, SalePrice = 79.99m, Description = "High performance disc brake calipers.", Inventory = 10, CategoryId = 1, ImageBlobName = "product_brakes_disc.jpg" },
            new Product { Id = 4, SkuNumber = "BAT-0001", Title = "12V Premium Car Battery", Price = 119.99m, SalePrice = 119.99m, Description = "Long-lasting high crank battery.", Inventory = 8, CategoryId = 4, ImageBlobName = "product_batteries_basic-battery.jpg" },
            new Product { Id = 5, SkuNumber = "OIL-0001", Title = "Synthetic Motor Oil 5W-30", Price = 29.99m, SalePrice = 24.99m, Description = "Full synthetic premium engine oil.", Inventory = 50, CategoryId = 5, ImageBlobName = "product_oil_premium-oil.jpg" }
        );
    }
}
