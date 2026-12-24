using Microsoft.EntityFrameworkCore;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Domain.Entities;
using MonoToMicro.Product.Infrastructure.Persistence;
using ProductEntity = MonoToMicro.Product.Domain.Entities.Product;

namespace MonoToMicro.Product.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _context;

    public ProductRepository(ProductDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductEntity>> GetAllAsync(int? categoryId = null, CancellationToken ct = default)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        return await query.OrderBy(p => p.Id).ToListAsync(ct);
    }

    public async Task<ProductEntity?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<ProductEntity>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().ToList();
        return await _context.Products
            .AsNoTracking()
            .Where(p => idList.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<ProductEntity?> GetBySkuAsync(string skuNumber, CancellationToken ct = default) =>
        await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.SkuNumber == skuNumber, ct);

    public async Task<bool> ExistsBySkuAsync(string skuNumber, CancellationToken ct = default) =>
        await _context.Products.AnyAsync(p => p.SkuNumber == skuNumber, ct);

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(CancellationToken ct = default) =>
        await _context.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);

    public async Task<Category?> GetCategoryByIdAsync(int categoryId, CancellationToken ct = default) =>
        await _context.Categories.FindAsync([categoryId], ct);

    public async Task<ProductEntity> AddAsync(ProductEntity product, CancellationToken ct = default)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(ct);
        return product;
    }

    public async Task UpdateAsync(ProductEntity product, CancellationToken ct = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(ProductEntity product, CancellationToken ct = default)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> TryDeductStockForEventAsync(OrderPlacedEvent orderPlacedEvent, CancellationToken ct = default)
    {
        var alreadyProcessed = await _context.ProcessedEvents
            .AsNoTracking()
            .AnyAsync(e => e.EventId == orderPlacedEvent.EventId, ct);

        if (alreadyProcessed)
            return false;

        _context.ProcessedEvents.Add(new ProcessedEvent
        {
            EventId = orderPlacedEvent.EventId,
            EventType = nameof(OrderPlacedEvent),
            OrderId = orderPlacedEvent.OrderId,
            ProcessedAtUtc = DateTime.UtcNow
        });

        foreach (var item in orderPlacedEvent.Items)
        {
            var product = await _context.Products.FindAsync([item.ProductId], ct);
            if (product is not null)
            {
                product.DeductStock(item.Quantity);
            }
        }

        try
        {
            await _context.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException)
        {
            // Concurrent duplicate delivery hit the EventId primary key constraint.
            var existsNow = await _context.ProcessedEvents
                .AsNoTracking()
                .AnyAsync(e => e.EventId == orderPlacedEvent.EventId, ct);

            if (existsNow)
                return false;

            throw;
        }
    }
}
