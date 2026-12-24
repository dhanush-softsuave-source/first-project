using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Domain.Entities;
using MonoToMicro.Ordering.Domain.Exceptions;

namespace MonoToMicro.Ordering.Infrastructure.Persistence;

/// <summary>
/// Single-document EF Core cart repository with TTL expiry and ETag optimistic concurrency.
/// Mirrors a Cosmos DB 'carts' container (partition key '/id', default TTL 7 days).
/// </summary>
public class EfCartRepository : ICartRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly OrderingDbContext _db;

    public EfCartRepository(OrderingDbContext db)
    {
        _db = db;
    }

    public async Task<CartDocument?> GetAsync(string cartId, CancellationToken ct = default)
    {
        var entity = await _db.CartDocuments.AsNoTracking().FirstOrDefaultAsync(c => c.Id == cartId, ct);
        if (entity is null)
            return null;

        if (entity.ExpiresAtUtc <= DateTime.UtcNow)
        {
            await DeleteAsync(cartId, ct);
            return null;
        }

        var items = JsonSerializer.Deserialize<List<CartLineItem>>(entity.PayloadJson, JsonOptions) ?? [];
        var remainingTtl = (int)Math.Max(0, (entity.ExpiresAtUtc - DateTime.UtcNow).TotalSeconds);

        return new CartDocument
        {
            Id = entity.Id,
            Items = items,
            ETag = entity.ETag,
            UpdatedAtUtc = entity.UpdatedAtUtc,
            ExpiresAtUtc = entity.ExpiresAtUtc,
            Ttl = remainingTtl
        };
    }

    public async Task<CartDocument> UpsertAsync(CartDocument cart, string? expectedETag = null, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        var ttlSeconds = cart.Ttl > 0 ? cart.Ttl : CartDocument.DefaultTtlSeconds;
        var newETag = Guid.NewGuid().ToString("N");
        var payloadJson = JsonSerializer.Serialize(cart.Items, JsonOptions);

        var existing = await _db.CartDocuments.FirstOrDefaultAsync(c => c.Id == cart.Id, ct);
        if (existing is null)
        {
            if (expectedETag is not null)
                throw new CartConcurrencyException(cart.Id);

            existing = new CartDocumentEntity
            {
                Id = cart.Id,
                PayloadJson = payloadJson,
                ETag = newETag,
                UpdatedAtUtc = now,
                ExpiresAtUtc = now.AddSeconds(ttlSeconds)
            };
            _db.CartDocuments.Add(existing);
        }
        else
        {
            if (expectedETag is not null && !string.Equals(existing.ETag, expectedETag, StringComparison.Ordinal))
                throw new CartConcurrencyException(cart.Id);

            existing.PayloadJson = payloadJson;
            existing.ETag = newETag;
            existing.UpdatedAtUtc = now;
            existing.ExpiresAtUtc = now.AddSeconds(ttlSeconds);
        }

        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new CartConcurrencyException(cart.Id);
        }

        cart.ETag = existing.ETag;
        cart.UpdatedAtUtc = existing.UpdatedAtUtc;
        cart.ExpiresAtUtc = existing.ExpiresAtUtc;
        cart.Ttl = ttlSeconds;
        return cart;
    }

    public async Task DeleteAsync(string cartId, CancellationToken ct = default)
    {
        var entity = await _db.CartDocuments.FirstOrDefaultAsync(c => c.Id == cartId, ct);
        if (entity is null)
            return;

        _db.CartDocuments.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
