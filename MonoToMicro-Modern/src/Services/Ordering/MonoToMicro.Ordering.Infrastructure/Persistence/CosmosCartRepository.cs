using System.Net;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Domain.Exceptions;

namespace MonoToMicro.Ordering.Infrastructure.Persistence;

public class CosmosCartRepository : ICartRepository
{
    private readonly Container _container;
    private readonly ILogger<CosmosCartRepository> _logger;

    public CosmosCartRepository(CosmosClient client, IOptions<CosmosOptions> options, ILogger<CosmosCartRepository> logger)
    {
        var opts = options.Value;
        _container = client.GetContainer(opts.DatabaseName, opts.CartsContainer);
        _logger = logger;
    }

    public async Task<CartDocument?> GetAsync(string cartId, CancellationToken ct = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<CartDocument>(cartId, new PartitionKey(cartId), cancellationToken: ct);
            _logger.LogInformation("Cosmos GET cart {CartId} cost {RU} RU", cartId, response.RequestCharge);

            var doc = response.Resource;
            doc.ETag = response.ETag;
            return doc;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<CartDocument> UpsertAsync(CartDocument cart, string? expectedETag = null, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        cart.Ttl = cart.Ttl > 0 ? cart.Ttl : CartDocument.DefaultTtlSeconds;
        cart.UpdatedAtUtc = now;
        cart.ExpiresAtUtc = now.AddSeconds(cart.Ttl);

        var requestOptions = new ItemRequestOptions
        {
            IfMatchEtag = expectedETag
        };

        try
        {
            var response = await _container.UpsertItemAsync(cart, new PartitionKey(cart.Id), requestOptions, ct);
            _logger.LogInformation("Cosmos UPSERT cart {CartId} cost {RU} RU", cart.Id, response.RequestCharge);

            var saved = response.Resource;
            saved.ETag = response.ETag;
            return saved;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.PreconditionFailed)
        {
            throw new CartConcurrencyException(cart.Id);
        }
    }

    public async Task DeleteAsync(string cartId, CancellationToken ct = default)
    {
        try
        {
            var response = await _container.DeleteItemAsync<CartDocument>(cartId, new PartitionKey(cartId), cancellationToken: ct);
            _logger.LogInformation("Cosmos DELETE cart {CartId} cost {RU} RU", cartId, response.RequestCharge);
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            // Already deleted or expired via TTL
        }
    }
}
