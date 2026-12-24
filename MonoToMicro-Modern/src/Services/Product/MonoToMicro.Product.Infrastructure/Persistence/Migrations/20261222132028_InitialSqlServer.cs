using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MonoToMicro.Product.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSqlServer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkuNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    SalePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Inventory = table.Column<int>(type: "int", nullable: false),
                    ImageBlobName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Brake pads, rotors, calipers, and hardware kits.", "Brakes" },
                    { 2, "Headlights, tail lights, fog lamps, and LED bulbs.", "Lighting" },
                    { 3, "All-season tires, alloy rims, and TPMS sensors.", "Wheels & Tires" },
                    { 4, "Automotive batteries, terminals, and jumper cables.", "Batteries" },
                    { 5, "Synthetic and conventional motor oils and fluids.", "Oil" },
                    { 6, "Oil, air, cabin, and fuel replacement filters.", "Filters" },
                    { 7, "Shocks, struts, control arms, and tie rods.", "Suspension & Steering" },
                    { 8, "Spark plugs, ignition coils, alternators, and fuses.", "Electrical & Ignition" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAtUtc", "Description", "ImageBlobName", "Inventory", "Price", "SalePrice", "SkuNumber", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High-performance front disc brake calipers.", "seed_brk-0001.jpg", 18, 89.99m, 79.99m, "BRK-0001", 0, "Disc Brake Calipers" },
                    { 2, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Low-dust quiet ceramic front brake pad set.", "seed_brk-0002.jpg", 35, 44.99m, 39.99m, "BRK-0002", 0, "Ceramic Front Brake Pads" },
                    { 3, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ventilated slotted front rotors for heat dissipation.", "seed_brk-0003.jpg", 14, 119.99m, 104.99m, "BRK-0003", 0, "Slotted Brake Rotors (Pair)" },
                    { 4, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Heavy-duty rear drum brake shoes with springs.", "seed_brk-0004.jpg", 22, 36.50m, 32.99m, "BRK-0004", 0, "Rear Drum Brake Shoe Kit" },
                    { 5, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High boiling point synthetic DOT 4 brake fluid.", "seed_brk-0005.jpg", 60, 14.99m, 12.99m, "BRK-0005", 0, "DOT 4 Brake Fluid (1L)" },
                    { 6, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Universal fitting bright halogen headlight bulbs.", "seed_lig-0001.jpg", 40, 38.99m, 34.99m, "LIG-0001", 0, "Halogen Headlights (2 Pack)" },
                    { 7, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Clear lens bugeye slot halogen headlight unit.", "seed_lig-0002.jpg", 15, 68.99m, 59.99m, "LIG-0002", 0, "Bugeye Headlight Assembly" },
                    { 8, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Waterproof 6000K white LED fog lamp pair.", "seed_lig-0003.jpg", 28, 54.99m, 49.99m, "LIG-0003", 0, "LED Fog Light Kit" },
                    { 9, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "OEM-style replacement red/clear rear tail light.", "seed_lig-0004.jpg", 12, 49.99m, 44.99m, "LIG-0004", 0, "Tail Light Assembly (Left)" },
                    { 10, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Energy-saving white LED cabin dome and map bulbs.", "seed_lig-0005.jpg", 75, 16.99m, 13.99m, "LIG-0005", 0, "LED Interior Dome Bulb Set" },
                    { 11, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Quiet long-tread all-season touring tire.", "seed_tir-0001.jpg", 24, 109.99m, 99.99m, "TIR-0001", 0, "All-Season Radial Tire 205/55R16" },
                    { 12, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lightweight matte silver aluminum alloy rim.", "seed_tir-0002.jpg", 10, 169.99m, 149.99m, "TIR-0002", 0, "17-Inch Alloy Wheel Rim" },
                    { 13, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Direct-fit programmable 315MHz pressure sensor.", "seed_tir-0003.jpg", 45, 34.99m, 29.99m, "TIR-0003", 0, "TPMS Tire Pressure Sensor" },
                    { 14, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Anti-rust conical seat chrome wheel lug nuts.", "seed_tir-0004.jpg", 50, 24.99m, 21.99m, "TIR-0004", 0, "Chrome Lug Nut Set (20 Pack)" },
                    { 15, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "12V portable air compressor with auto shutoff.", "seed_tir-0005.jpg", 30, 42.99m, 37.99m, "TIR-0005", 0, "Digital Tire Inflator Pump" },
                    { 16, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Long-lasting high cold-crank AGM starter battery.", "seed_bat-0001.jpg", 16, 149.99m, 134.99m, "BAT-0001", 0, "12V Premium Car Battery 650 CCA" },
                    { 17, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "4-gauge copper-clad insulated booster cables.", "seed_bat-0002.jpg", 26, 39.99m, 34.99m, "BAT-0002", 0, "Heavy-Duty Jumper Cables (20 ft)" },
                    { 18, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Corrosion-resistant brass positive/negative clamps.", "seed_bat-0003.jpg", 55, 15.99m, 13.49m, "BAT-0003", 0, "Battery Terminal Clamp Pair" },
                    { 19, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Automatic 12V 4A maintainer and desulfator charger.", "seed_bat-0004.jpg", 20, 49.99m, 44.99m, "BAT-0004", 0, "Smart Trickle Battery Charger" },
                    { 20, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Universal steel battery tray with J-bolt clamps.", "seed_bat-0005.jpg", 32, 22.99m, 19.99m, "BAT-0005", 0, "Battery Hold-Down Tray Kit" },
                    { 21, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Full synthetic wear-protection engine oil.", "seed_oil-0001.jpg", 65, 34.99m, 29.99m, "OIL-0001", 0, "Synthetic Motor Oil 5W-30 (5L)" },
                    { 22, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Fuel-economy formula full synthetic engine oil.", "seed_oil-0002.jpg", 52, 36.99m, 31.99m, "OIL-0002", 0, "Synthetic Motor Oil 0W-20 (5L)" },
                    { 23, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Multi-vehicle synthetic automatic transmission fluid.", "seed_oil-0003.jpg", 38, 28.99m, 24.99m, "OIL-0003", 0, "ATF Automatic Transmission Fluid" },
                    { 24, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Anti-foam protective hydraulic power steering fluid.", "seed_oil-0004.jpg", 48, 11.99m, 9.99m, "OIL-0004", 0, "Power Steering Fluid (1L)" },
                    { 25, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Premixed rust-inhibiting antifreeze engine coolant.", "seed_oil-0005.jpg", 44, 19.99m, 17.49m, "OIL-0005", 0, "Extended-Life Coolant 50/50 (4L)" },
                    { 26, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High-efficiency pleated media oil filter element.", "seed_flt-0001.jpg", 90, 12.99m, 10.99m, "FLT-0001", 0, "Spin-On Engine Oil Filter" },
                    { 27, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High-airflow washable panel engine air filter.", "seed_flt-0002.jpg", 58, 21.99m, 18.99m, "FLT-0002", 0, "Engine Intake Air Filter" },
                    { 28, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Removes dust, pollen, and odors from cabin AC.", "seed_flt-0003.jpg", 64, 18.99m, 15.99m, "FLT-0003", 0, "Activated Carbon Cabin Filter" },
                    { 29, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Metal housing fine-mesh fuel filtration unit.", "seed_flt-0004.jpg", 40, 16.50m, 14.25m, "FLT-0004", 0, "Inline Fuel Filter Kit" },
                    { 30, 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pan gasket and screen filter service kit.", "seed_flt-0005.jpg", 23, 29.99m, 25.99m, "FLT-0005", 0, "Transmission Filter & Gasket" },
                    { 31, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nitrogen-charged twin-tube ride control shocks.", "seed_sus-0001.jpg", 14, 94.99m, 84.99m, "SUS-0001", 0, "Front Gas Shock Absorbers (Pair)" },
                    { 32, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Pre-assembled spring and strut ready to bolt on.", "seed_sus-0002.jpg", 11, 139.99m, 124.99m, "SUS-0002", 0, "Complete Coil Strut Assembly" },
                    { 33, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Stamped steel control arm with pressed bushing.", "seed_sus-0003.jpg", 16, 74.99m, 64.99m, "SUS-0003", 0, "Lower Control Arm w/ Ball Joint" },
                    { 34, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Greaseable forged steering outer tie rod joint.", "seed_sus-0004.jpg", 34, 27.99m, 23.99m, "SUS-0004", 0, "Outer Tie Rod End" },
                    { 35, 7, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Heavy-duty anti-roll bar end link replacement set.", "seed_sus-0005.jpg", 29, 31.99m, 27.99m, "SUS-0005", 0, "Sway Bar Stabilizer Link Pair" },
                    { 36, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Long-life fine-wire iridium ignition spark plugs.", "seed_elc-0001.jpg", 70, 32.99m, 28.99m, "ELC-0001", 0, "Iridium Spark Plugs (4 Pack)" },
                    { 37, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "High-voltage epoxy-sealed coil-on-plug unit.", "seed_elc-0002.jpg", 25, 46.99m, 41.99m, "ELC-0002", 0, "Direct Ignition Coil Pack" },
                    { 38, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bench-tested high-output 12V charging alternator.", "seed_elc-0003.jpg", 9, 179.99m, 159.99m, "ELC-0003", 0, "130A Remanufactured Alternator" },
                    { 39, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "120-piece color-coded 5A to 30A automotive fuses.", "seed_elc-0004.jpg", 85, 13.99m, 11.49m, "ELC-0004", 0, "Mini Blade Fuse Assortment Kit" },
                    { 40, 8, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Heated stainless-steel exhaust emissions O2 sensor.", "seed_elc-0005.jpg", 19, 58.99m, 52.99m, "ELC-0005", 0, "Oxygen (O2) Downstream Sensor" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_SkuNumber",
                table: "Products",
                column: "SkuNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
