using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Contracts.DTOs;

namespace MonoToMicro.Catalog.Application.Features.Products.Queries;

public class GetProductsHandler
{
    private readonly ICatalogDbContext _db;

    public GetProductsHandler(ICatalogDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductSummaryDto>> HandleAsync(int? categoryId, CancellationToken cancellationToken = default)
    {
        var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        return await query
            .Select(p => new ProductSummaryDto(p.Id, p.SkuNumber, p.Title, p.Price, p.Inventory, p.ImageBlobName))
            .ToListAsync(cancellationToken);
    }
}
