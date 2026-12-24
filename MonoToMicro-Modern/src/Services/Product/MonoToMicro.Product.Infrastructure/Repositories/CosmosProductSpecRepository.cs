using System.Net;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MonoToMicro.Product.Application.DTOs;
using MonoToMicro.Product.Application.Interfaces;

namespace MonoToMicro.Product.Infrastructure.Repositories;

public class CosmosProductSpecRepository : IProductSpecRepository
{
    private readonly Container _container;
    private readonly ILogger<CosmosProductSpecRepository> _logger;

    public CosmosProductSpecRepository(
        CosmosClient client,
        IOptions<CosmosOptions> options,
        ILogger<CosmosProductSpecRepository> logger)
    {
        var opts = options.Value;
        _container = client.GetContainer(opts.DatabaseName, opts.SpecsContainer);
        _logger = logger;
    }

    public async Task<ProductSpecDocument?> GetBySkuAsync(string skuNumber, string categoryId, CancellationToken ct = default)
    {
        try
        {
            var response = await _container.ReadItemAsync<ProductSpecDocument>(
                skuNumber,
                new PartitionKey(categoryId),
                cancellationToken: ct);

            _logger.LogInformation("Cosmos GET spec {Sku} (cat {CategoryId}) cost {RU} RU", skuNumber, categoryId, response.RequestCharge);
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<ProductSpecDocument> UpsertAsync(ProductSpecDocument document, CancellationToken ct = default)
    {
        var response = await _container.UpsertItemAsync(
            document,
            new PartitionKey(document.CategoryId),
            cancellationToken: ct);

        _logger.LogInformation("Cosmos UPSERT spec {Sku} (cat {CategoryId}) cost {RU} RU", document.Id, document.CategoryId, response.RequestCharge);
        return response.Resource;
    }

    public async Task<IReadOnlyList<ProductSpecDocument>> FindByVehicleAsync(string make, string model, int year, CancellationToken ct = default)
    {
        var query = new QueryDefinition("""
            SELECT * FROM c
            WHERE EXISTS (
                SELECT VALUE v FROM v IN c.compatibleVehicles
                WHERE STRINGEQUALS(v.make, @make, true)
                  AND STRINGEQUALS(v.model, @model, true)
                  AND @year >= v.yearFrom AND @year <= v.yearTo
            )
            """)
            .WithParameter("@make", make)
            .WithParameter("@model", model)
            .WithParameter("@year", year);

        var results = new List<ProductSpecDocument>();
        var totalRu = 0.0;

        using var iterator = _container.GetItemQueryIterator<ProductSpecDocument>(query);
        while (iterator.HasMoreResults)
        {
            var page = await iterator.ReadNextAsync(ct);
            totalRu += page.RequestCharge;
            results.AddRange(page);
        }

        _logger.LogInformation("Cosmos QUERY fitment ({Make} {Model} {Year}) returned {Count} items, cost {RU} RU",
            make, model, year, results.Count, totalRu);

        return results;
    }
}
