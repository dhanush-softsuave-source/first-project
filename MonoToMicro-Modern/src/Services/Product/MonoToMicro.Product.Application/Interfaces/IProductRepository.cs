using MonoToMicro.Contracts.Events;
using MonoToMicro.Product.Domain.Entities;
using ProductEntity = MonoToMicro.Product.Domain.Entities.Product;

namespace MonoToMicro.Product.Application.Interfaces;

public interface IProductRepository
{
    Task<IReadOnlyList<ProductEntity>> GetAllAsync(int? categoryId = null, CancellationToken ct = default);
    Task<ProductEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ProductEntity>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<ProductEntity?> GetBySkuAsync(string skuNumber, CancellationToken ct = default);
    Task<bool> ExistsBySkuAsync(string skuNumber, CancellationToken ct = default);
    Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default);
    Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken ct = default);
    Task<ProductEntity> AddAsync(ProductEntity product, CancellationToken ct = default);
    Task UpdateAsync(ProductEntity product, CancellationToken ct = default);
    Task DeleteAsync(ProductEntity product, CancellationToken ct = default);
    Task<bool> TryDeductStockForEventAsync(OrderPlacedEvent orderPlacedEvent, CancellationToken ct = default);
}
