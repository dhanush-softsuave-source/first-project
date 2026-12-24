using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MonoToMicro.Product.Domain.Enums;
using ProductEntity = MonoToMicro.Product.Domain.Entities.Product;

namespace MonoToMicro.Product.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<ProductEntity>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<ProductEntity> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.SkuNumber).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Description).HasMaxLength(1000);
        builder.Property(p => p.Price).HasPrecision(18, 2);
        builder.Property(p => p.SalePrice).HasPrecision(18, 2);
        builder.Property(p => p.ImageBlobName).IsRequired().HasMaxLength(255);

        builder.HasIndex(p => p.SkuNumber).IsUnique();

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            // Category 1: Brakes
            NewSeedProduct(1,  "BRK-0001", "Disc Brake Calipers",             "High-performance front disc brake calipers.",              89.99m,  79.99m, 18, 1),
            NewSeedProduct(2,  "BRK-0002", "Ceramic Front Brake Pads",        "Low-dust quiet ceramic front brake pad set.",              44.99m,  39.99m, 35, 1),
            NewSeedProduct(3,  "BRK-0003", "Slotted Brake Rotors (Pair)",     "Ventilated slotted front rotors for heat dissipation.",   119.99m, 104.99m, 14, 1),
            NewSeedProduct(4,  "BRK-0004", "Rear Drum Brake Shoe Kit",        "Heavy-duty rear drum brake shoes with springs.",           36.50m,  32.99m, 22, 1),
            NewSeedProduct(5,  "BRK-0005", "DOT 4 Brake Fluid (1L)",          "High boiling point synthetic DOT 4 brake fluid.",          14.99m,  12.99m, 60, 1),

            // Category 2: Lighting
            NewSeedProduct(6,  "LIG-0001", "Halogen Headlights (2 Pack)",     "Universal fitting bright halogen headlight bulbs.",        38.99m,  34.99m, 40, 2),
            NewSeedProduct(7,  "LIG-0002", "Bugeye Headlight Assembly",       "Clear lens bugeye slot halogen headlight unit.",           68.99m,  59.99m, 15, 2),
            NewSeedProduct(8,  "LIG-0003", "LED Fog Light Kit",               "Waterproof 6000K white LED fog lamp pair.",                54.99m,  49.99m, 28, 2),
            NewSeedProduct(9,  "LIG-0004", "Tail Light Assembly (Left)",      "OEM-style replacement red/clear rear tail light.",         49.99m,  44.99m, 12, 2),
            NewSeedProduct(10, "LIG-0005", "LED Interior Dome Bulb Set",      "Energy-saving white LED cabin dome and map bulbs.",        16.99m,  13.99m, 75, 2),

            // Category 3: Wheels & Tires
            NewSeedProduct(11, "TIR-0001", "All-Season Radial Tire 205/55R16","Quiet long-tread all-season touring tire.",               109.99m,  99.99m, 24, 3),
            NewSeedProduct(12, "TIR-0002", "17-Inch Alloy Wheel Rim",         "Lightweight matte silver aluminum alloy rim.",            169.99m, 149.99m, 10, 3),
            NewSeedProduct(13, "TIR-0003", "TPMS Tire Pressure Sensor",       "Direct-fit programmable 315MHz pressure sensor.",          34.99m,  29.99m, 45, 3),
            NewSeedProduct(14, "TIR-0004", "Chrome Lug Nut Set (20 Pack)",    "Anti-rust conical seat chrome wheel lug nuts.",            24.99m,  21.99m, 50, 3),
            NewSeedProduct(15, "TIR-0005", "Digital Tire Inflator Pump",      "12V portable air compressor with auto shutoff.",           42.99m,  37.99m, 30, 3),

            // Category 4: Batteries
            NewSeedProduct(16, "BAT-0001", "12V Premium Car Battery 650 CCA", "Long-lasting high cold-crank AGM starter battery.",       149.99m, 134.99m, 16, 4),
            NewSeedProduct(17, "BAT-0002", "Heavy-Duty Jumper Cables (20 ft)","4-gauge copper-clad insulated booster cables.",            39.99m,  34.99m, 26, 4),
            NewSeedProduct(18, "BAT-0003", "Battery Terminal Clamp Pair",     "Corrosion-resistant brass positive/negative clamps.",      15.99m,  13.49m, 55, 4),
            NewSeedProduct(19, "BAT-0004", "Smart Trickle Battery Charger",   "Automatic 12V 4A maintainer and desulfator charger.",      49.99m,  44.99m, 20, 4),
            NewSeedProduct(20, "BAT-0005", "Battery Hold-Down Tray Kit",      "Universal steel battery tray with J-bolt clamps.",         22.99m,  19.99m, 32, 4),

            // Category 5: Oil
            NewSeedProduct(21, "OIL-0001", "Synthetic Motor Oil 5W-30 (5L)",  "Full synthetic wear-protection engine oil.",               34.99m,  29.99m, 65, 5),
            NewSeedProduct(22, "OIL-0002", "Synthetic Motor Oil 0W-20 (5L)",  "Fuel-economy formula full synthetic engine oil.",          36.99m,  31.99m, 52, 5),
            NewSeedProduct(23, "OIL-0003", "ATF Automatic Transmission Fluid","Multi-vehicle synthetic automatic transmission fluid.",    28.99m,  24.99m, 38, 5),
            NewSeedProduct(24, "OIL-0004", "Power Steering Fluid (1L)",       "Anti-foam protective hydraulic power steering fluid.",     11.99m,   9.99m, 48, 5),
            NewSeedProduct(25, "OIL-0005", "Extended-Life Coolant 50/50 (4L)","Premixed rust-inhibiting antifreeze engine coolant.",      19.99m,  17.49m, 44, 5),

            // Category 6: Filters
            NewSeedProduct(26, "FLT-0001", "Spin-On Engine Oil Filter",       "High-efficiency pleated media oil filter element.",        12.99m,  10.99m, 90, 6),
            NewSeedProduct(27, "FLT-0002", "Engine Intake Air Filter",        "High-airflow washable panel engine air filter.",           21.99m,  18.99m, 58, 6),
            NewSeedProduct(28, "FLT-0003", "Activated Carbon Cabin Filter",   "Removes dust, pollen, and odors from cabin AC.",           18.99m,  15.99m, 64, 6),
            NewSeedProduct(29, "FLT-0004", "Inline Fuel Filter Kit",          "Metal housing fine-mesh fuel filtration unit.",            16.50m,  14.25m, 40, 6),
            NewSeedProduct(30, "FLT-0005", "Transmission Filter & Gasket",    "Pan gasket and screen filter service kit.",                29.99m,  25.99m, 23, 6),

            // Category 7: Suspension & Steering
            NewSeedProduct(31, "SUS-0001", "Front Gas Shock Absorbers (Pair)","Nitrogen-charged twin-tube ride control shocks.",          94.99m,  84.99m, 14, 7),
            NewSeedProduct(32, "SUS-0002", "Complete Coil Strut Assembly",    "Pre-assembled spring and strut ready to bolt on.",        139.99m, 124.99m, 11, 7),
            NewSeedProduct(33, "SUS-0003", "Lower Control Arm w/ Ball Joint", "Stamped steel control arm with pressed bushing.",          74.99m,  64.99m, 16, 7),
            NewSeedProduct(34, "SUS-0004", "Outer Tie Rod End",               "Greaseable forged steering outer tie rod joint.",          27.99m,  23.99m, 34, 7),
            NewSeedProduct(35, "SUS-0005", "Sway Bar Stabilizer Link Pair",   "Heavy-duty anti-roll bar end link replacement set.",       31.99m,  27.99m, 29, 7),

            // Category 8: Electrical & Ignition
            NewSeedProduct(36, "ELC-0001", "Iridium Spark Plugs (4 Pack)",    "Long-life fine-wire iridium ignition spark plugs.",        32.99m,  28.99m, 70, 8),
            NewSeedProduct(37, "ELC-0002", "Direct Ignition Coil Pack",       "High-voltage epoxy-sealed coil-on-plug unit.",             46.99m,  41.99m, 25, 8),
            NewSeedProduct(38, "ELC-0003", "130A Remanufactured Alternator",  "Bench-tested high-output 12V charging alternator.",       179.99m, 159.99m,  9, 8),
            NewSeedProduct(39, "ELC-0004", "Mini Blade Fuse Assortment Kit",  "120-piece color-coded 5A to 30A automotive fuses.",        13.99m,  11.49m, 85, 8),
            NewSeedProduct(40, "ELC-0005", "Oxygen (O2) Downstream Sensor",   "Heated stainless-steel exhaust emissions O2 sensor.",      58.99m,  52.99m, 19, 8)
        );
    }

    private static ProductEntity NewSeedProduct(
        int id,
        string sku,
        string title,
        string description,
        decimal price,
        decimal salePrice,
        int inventory,
        int categoryId) => new()
    {
        Id = id,
        SkuNumber = sku,
        Title = title,
        Description = description,
        Price = price,
        SalePrice = salePrice,
        Inventory = inventory,
        CategoryId = categoryId,
        ImageBlobName = $"seed_{sku.ToLowerInvariant()}.jpg",
        Status = inventory == 0 ? ProductStatus.OutOfStock : ProductStatus.Active,
        CreatedAtUtc = SeedDate
    };
}
