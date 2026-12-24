using Microsoft.EntityFrameworkCore;
using MonoToMicro.Contracts.DTOs;
using MonoToMicro.Contracts.Events;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Domain.Entities;
using MonoToMicro.Ordering.Domain.Enums;
using MonoToMicro.Ordering.Domain.Exceptions;

namespace MonoToMicro.Ordering.Application.Features.Orders;

public record CheckoutCommand(
    string CartId,
    string Username,
    string Name,
    string Email,
    string Address,
    string City,
    string State,
    string PostalCode,
    string Country,
    string Phone);

public record CheckoutResult(
    bool Success,
    int? OrderId,
    decimal? Total,
    string? Error,
    List<StockItemResult>? UnavailableItems,
    bool IsServiceUnavailable = false);

public class OrderService
{
    private readonly IOrderingDbContext _db;
    private readonly ICartRepository _cartRepository;
    private readonly ICatalogServiceClient _catalogService;
    private readonly IMessagePublisher _messagePublisher;

    public OrderService(
        IOrderingDbContext db,
        ICartRepository cartRepository,
        ICatalogServiceClient catalogService,
        IMessagePublisher messagePublisher)
    {
        _db = db;
        _cartRepository = cartRepository;
        _catalogService = catalogService;
        _messagePublisher = messagePublisher;
    }

    public async Task<CheckoutResult> CheckoutAsync(CheckoutCommand command, CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetAsync(command.CartId, cancellationToken);
        if (cart is null || cart.Items.Count == 0)
        {
            throw new EmptyCartException(command.CartId);
        }

        // 1. Synchronous stock & authoritative price check (fail closed if Product/Catalog is unreachable)
        var stockItems = cart.Items.Select(c => new StockItemRequest(c.ProductId, c.Count)).ToList();
        var stockResult = await _catalogService.CheckStockAsync(stockItems);

        if (stockResult is null)
        {
            return new CheckoutResult(
                Success: false,
                OrderId: null,
                Total: null,
                Error: "Unable to verify stock. Product/Catalog service is unavailable.",
                UnavailableItems: null,
                IsServiceUnavailable: true);
        }

        if (!stockResult.IsAvailable)
        {
            var unavailable = stockResult.Results.Where(r => !r.InStock).ToList();
            return new CheckoutResult(false, null, null, "Items out of stock", unavailable);
        }

        // 2. Build order using immutable product snapshots & authoritative server-side prices
        var stockByProductId = stockResult.Results
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => g.First());

        var order = new Order
        {
            OrderDate = DateTime.UtcNow,
            Username = command.Username,
            Name = command.Name,
            Email = command.Email,
            Address = command.Address,
            City = command.City,
            State = command.State,
            PostalCode = command.PostalCode,
            Country = command.Country,
            Phone = command.Phone,
            Status = OrderStatus.Submitted
        };

        foreach (var item in cart.Items)
        {
            stockByProductId.TryGetValue(item.ProductId, out var snapshot);
            var authoritativePrice = snapshot?.CurrentUnitPrice ?? item.UnitPrice;

            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                SkuNumber = snapshot?.SkuNumber ?? string.Empty,
                ProductTitle = snapshot?.Title ?? string.Empty,
                ImageBlobName = snapshot?.ImageBlobName,
                Count = item.Count,
                UnitPrice = authoritativePrice
            });
        }

        order.Total = order.OrderDetails.Sum(d => d.Count * d.UnitPrice);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        await _cartRepository.DeleteAsync(command.CartId, cancellationToken);

        // 3. Asynchronously publish OrderPlacedEvent to Azure Service Bus
        var orderPlacedEvent = new OrderPlacedEvent
        {
            OrderId = order.Id,
            CustomerUsername = order.Username,
            TotalAmount = order.Total,
            Items = order.OrderDetails.Select(d => new OrderItemDto(d.ProductId, d.Count, d.UnitPrice)).ToList()
        };

        await _messagePublisher.PublishOrderPlacedEventAsync(orderPlacedEvent);

        return new CheckoutResult(true, order.Id, order.Total, null, null);
    }

    public async Task<Order?> GetOrderByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _db.Orders.AsNoTracking()
            .Include(o => o.OrderDetails)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<List<Order>> GetOrdersByUserAsync(string username, CancellationToken cancellationToken = default)
    {
        return await _db.Orders.AsNoTracking()
            .Include(o => o.OrderDetails)
            .Where(o => o.Username == username)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
    }
}
