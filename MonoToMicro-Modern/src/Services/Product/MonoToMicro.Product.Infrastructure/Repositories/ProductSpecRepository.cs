using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MonoToMicro.Product.Application.DTOs;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Domain.Entities;
using MonoToMicro.Product.Infrastructure.Persistence;

namespace MonoToMicro.Product.Infrastructure.Repositories;

/// <summary>
/// EF Core JSON-document implementation of <see cref="IProductSpecRepository"/>.
/// Structured with composite key (CategoryId, SkuNumber) so swapping in a Cosmos DB
/// container ('product-specs', partition key '/categoryId') requires only a DI change.
/// </summary>
public class ProductSpecRepository : IProductSpecRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly ProductDbContext _context;

    public ProductSpecRepository(ProductDbContext context)
    {
        _context = context;
    }

    public async Task<ProductSpecDocument?> GetBySkuAsync(string skuNumber, string categoryId, CancellationToken ct = default)
    {
        if (!int.TryParse(categoryId, out var catId))
            return null;

        var entity = await _context.ProductSpecs
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.CategoryId == catId && s.SkuNumber == skuNumber, ct);

        return entity is null ? null : ToDocument(entity);
    }

    public async Task<ProductSpecDocument> UpsertAsync(ProductSpecDocument document, CancellationToken ct = default)
    {
        if (!int.TryParse(document.CategoryId, out var catId))
            throw new ArgumentException($"Invalid category ID '{document.CategoryId}'.");

        var specsJson = JsonSerializer.Serialize(document.Specs, JsonOptions);
        var vehiclesJson = JsonSerializer.Serialize(document.CompatibleVehicles, JsonOptions);
        var now = DateTime.UtcNow;

        var existing = await _context.ProductSpecs
            .FirstOrDefaultAsync(s => s.CategoryId == catId && s.SkuNumber == document.Id, ct);

        if (existing is null)
        {
            existing = new ProductSpec
            {
                CategoryId = catId,
                SkuNumber = document.Id,
                SpecsJson = specsJson,
                CompatibleVehiclesJson = vehiclesJson,
                UpdatedAtUtc = now
            };
            _context.ProductSpecs.Add(existing);
        }
        else
        {
            existing.SpecsJson = specsJson;
            existing.CompatibleVehiclesJson = vehiclesJson;
            existing.UpdatedAtUtc = now;
        }

        await _context.SaveChangesAsync(ct);
        return ToDocument(existing);
    }

    public async Task<IReadOnlyList<ProductSpecDocument>> FindByVehicleAsync(string make, string model, int year, CancellationToken ct = default)
    {
        var all = await _context.ProductSpecs.AsNoTracking().ToListAsync(ct);
        var matches = new List<ProductSpecDocument>();

        foreach (var entity in all)
        {
            var doc = ToDocument(entity);
            if (doc.CompatibleVehicles.Any(v =>
                string.Equals(v.Make, make, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(v.Model, model, StringComparison.OrdinalIgnoreCase) &&
                year >= v.YearFrom && year <= v.YearTo))
            {
                matches.Add(doc);
            }
        }

        return matches;
    }

    private static ProductSpecDocument ToDocument(ProductSpec entity)
    {
        var specs = JsonSerializer.Deserialize<Dictionary<string, object?>>(entity.SpecsJson, JsonOptions)
            ?? new Dictionary<string, object?>();
        var vehicles = JsonSerializer.Deserialize<List<VehicleFitment>>(entity.CompatibleVehiclesJson, JsonOptions)
            ?? [];

        return new ProductSpecDocument(
            entity.SkuNumber,
            entity.CategoryId.ToString(),
            specs,
            vehicles,
            entity.UpdatedAtUtc);
    }
}
