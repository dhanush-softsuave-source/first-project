using MonoToMicro.Contracts.DTOs;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Product.Application.DTOs;

namespace MonoToMicro.Product.Application.Interfaces;

public interface IProductService
{
    Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(int? categoryId = null, CancellationToken ct = default);
    Task<ProductResponse> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductResponse> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default);
    Task<(Stream Content, string ContentType)?> GetImageAsync(int id, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<StockCheckResponse> CheckStockAsync(StockCheckRequest request, CancellationToken ct = default);
    Task<bool> DeductStockForEventAsync(OrderPlacedEvent orderPlacedEvent, CancellationToken ct = default);
    Task<ProductSpecDocument?> GetSpecsAsync(int productId, CancellationToken ct = default);
    Task<ProductSpecDocument> UpsertSpecsAsync(int productId, UpsertProductSpecRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<ProductSpecDocument>> FindByVehicleAsync(string make, string model, int year, CancellationToken ct = default);
}
