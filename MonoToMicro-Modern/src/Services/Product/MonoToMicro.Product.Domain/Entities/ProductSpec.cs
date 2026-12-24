namespace MonoToMicro.Product.Domain.Entities;

/// <summary>
/// Stores schema-less category-specific product specifications and vehicle fitment data
/// as JSON documents (mirroring a future Azure Cosmos DB 'product-specs' container partitioned by CategoryId).
/// </summary>
public class ProductSpec
{
    public string SkuNumber { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string SpecsJson { get; set; } = "{}";
    public string CompatibleVehiclesJson { get; set; } = "[]";
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
