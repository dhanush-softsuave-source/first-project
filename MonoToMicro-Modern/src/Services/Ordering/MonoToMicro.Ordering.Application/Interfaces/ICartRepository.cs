namespace MonoToMicro.Ordering.Application.Interfaces;

public record CartLineItem(int ProductId, int Count, decimal UnitPrice, DateTime DateCreated);

/// <summary>
/// Document-shaped cart aggregate designed for Cosmos DB ('carts' container, pk '/id', TTL enabled).
/// </summary>
public class CartDocument
{
    public const int DefaultTtlSeconds = 60 * 60 * 24 * 7; // 7 days

    public string Id { get; set; } = string.Empty;
    public List<CartLineItem> Items { get; set; } = [];
    public string ETag { get; set; } = string.Empty;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAtUtc { get; set; } = DateTime.UtcNow.AddSeconds(DefaultTtlSeconds);
    public int Ttl { get; set; } = DefaultTtlSeconds;
}

public interface ICartRepository
{
    Task<CartDocument?> GetAsync(string cartId, CancellationToken ct = default);
    Task<CartDocument> UpsertAsync(CartDocument cart, string? expectedETag = null, CancellationToken ct = default);
    Task DeleteAsync(string cartId, CancellationToken ct = default);
}
