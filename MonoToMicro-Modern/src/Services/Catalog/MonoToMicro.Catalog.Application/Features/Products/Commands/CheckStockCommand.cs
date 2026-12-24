using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Contracts.DTOs;

namespace MonoToMicro.Catalog.Application.Features.Products.Commands;

public class CheckStockHandler
{
    private readonly ICatalogDbContext _db;

    public CheckStockHandler(ICatalogDbContext db)
    {
        _db = db;
    }

    public async Task<StockCheckResponse> HandleAsync(StockCheckRequest request, CancellationToken cancellationToken = default)
    {
        var results = new List<StockItemResult>();
        bool allAvailable = true;

        foreach (var item in request.Items)
        {
            var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == item.ProductId, cancellationToken);
            if (product == null || product.Inventory < item.Quantity)
            {
                allAvailable = false;
                results.Add(new StockItemResult(
                    item.ProductId,
                    InStock: false,
                    AvailableQuantity: product?.Inventory ?? 0,
                    SkuNumber: product?.SkuNumber,
                    Title: product?.Title,
                    CurrentUnitPrice: product is null ? null : (product.SalePrice > 0 ? product.SalePrice : product.Price),
                    ImageBlobName: product?.ImageBlobName));
            }
            else
            {
                results.Add(new StockItemResult(
                    item.ProductId,
                    InStock: true,
                    AvailableQuantity: product.Inventory,
                    SkuNumber: product.SkuNumber,
                    Title: product.Title,
                    CurrentUnitPrice: product.SalePrice > 0 ? product.SalePrice : product.Price,
                    ImageBlobName: product.ImageBlobName));
            }
        }

        return new StockCheckResponse(allAvailable, results);
    }
}
