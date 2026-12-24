namespace MonoToMicro.Ordering.Domain.Entities;

/// <summary>
/// Single-document cart storage entity with TTL expiry and ETag optimistic concurrency.
/// Mirrors a future Azure Cosmos DB 'carts' container (id = CartId, partition key = /id).
/// </summary>
public class CartDocumentEntity
{
    public string Id { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = "[]";
    public string ETag { get; set; } = Guid.NewGuid().ToString("N");
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddDays(7);
}
