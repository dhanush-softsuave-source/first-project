using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Contracts.Events;

namespace MonoToMicro.Catalog.Application.Features.Products.Commands;

public class DeductStockHandler
{
    private readonly ICatalogDbContext _db;

    public DeductStockHandler(ICatalogDbContext db)
    {
        _db = db;
    }

    public async Task HandleAsync(List<OrderItemDto> items, CancellationToken cancellationToken = default)
    {
        foreach (var item in items)
        {
            var product = await _db.Products.FindAsync(new object[] { item.ProductId }, cancellationToken);
            if (product != null)
            {
                product.DeductStock(item.Quantity);
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
