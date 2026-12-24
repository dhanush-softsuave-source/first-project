using MonoToMicro.Product.Application.DTOs;

namespace MonoToMicro.Product.Application.Interfaces;

/// <summary>
/// Repository abstraction shaped for Azure Cosmos DB (partition key: categoryId, id: skuNumber).
/// Backed by EF Core JSON document storage until Cosmos DB is configured.
/// </summary>
public interface IProductSpecRepository
{
    Task<ProductSpecDocument?> GetBySkuAsync(string skuNumber, string categoryId, CancellationToken ct = default);
    Task<ProductSpecDocument> UpsertAsync(ProductSpecDocument document, CancellationToken ct = default);
    Task<IReadOnlyList<ProductSpecDocument>> FindByVehicleAsync(string make, string model, int year, CancellationToken ct = default);
}
