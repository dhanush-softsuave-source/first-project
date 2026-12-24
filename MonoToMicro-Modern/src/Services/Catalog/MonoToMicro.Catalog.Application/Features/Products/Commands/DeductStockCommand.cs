using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Catalog.Domain.Entities;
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

    /// <summary>
    /// Idempotently deducts stock for an OrderPlacedEvent.
    /// Returns true if the event was processed, false if it was already processed.
    /// </summary>
    public async Task<bool> HandleEventAsync(OrderPlacedEvent orderPlacedEvent, CancellationToken cancellationToken = default)
    {
        var alreadyProcessed = await _db.ProcessedEvents
            .AsNoTracking()
            .AnyAsync(e => e.EventId == orderPlacedEvent.EventId, cancellationToken);

        if (alreadyProcessed)
            return false;

        _db.ProcessedEvents.Add(new ProcessedEvent
        {
            EventId = orderPlacedEvent.EventId,
            EventType = nameof(OrderPlacedEvent),
            OrderId = orderPlacedEvent.OrderId,
            ProcessedAtUtc = DateTime.UtcNow
        });

        foreach (var item in orderPlacedEvent.Items)
        {
            var product = await _db.Products.FindAsync(new object[] { item.ProductId }, cancellationToken);
            if (product != null)
            {
                product.DeductStock(item.Quantity);
            }
        }

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            // Concurrent duplicate delivery hit the EventId primary key constraint.
            var existsNow = await _db.ProcessedEvents
                .AsNoTracking()
                .AnyAsync(e => e.EventId == orderPlacedEvent.EventId, cancellationToken);

            if (existsNow)
                return false;

            throw;
        }
    }
}
