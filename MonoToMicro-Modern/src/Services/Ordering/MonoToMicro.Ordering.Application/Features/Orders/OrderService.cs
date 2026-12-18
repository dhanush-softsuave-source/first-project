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

public record CheckoutResult(bool Success, int? OrderId, decimal? Total, string? Error, List<StockItemResult>? UnavailableItems);

public class OrderService
{
    private readonly IOrderingDbContext _db;
    private readonly ICatalogServiceClient _catalogService;
    private readonly IMessagePublisher _messagePublisher;

    public OrderService(
        IOrderingDbContext db,
        ICatalogServiceClient catalogService,
        IMessagePublisher messagePublisher)
    {
        _db = db;
        _catalogService = catalogService;
        _messagePublisher = messagePublisher;
    }

    public async Task<CheckoutResult> CheckoutAsync(CheckoutCommand command, CancellationToken cancellationToken = default)
    {
        var cartItems = await _db.CartItems.Where(c => c.CartId == command.CartId).ToListAsync(cancellationToken);
        if (cartItems.Count == 0)
        {
            throw new EmptyCartException(command.CartId);
        }

        // 1. Synchronous stock check
        var stockItems = cartItems.Select(c => new StockItemRequest(c.ProductId, c.Count)).ToList();
        var stockResult = await _catalogService.CheckStockAsync(stockItems);

        if (stockResult != null && !stockResult.IsAvailable)
        {
            var unavailable = stockResult.Results.Where(r => !r.InStock).ToList();
            return new CheckoutResult(false, null, null, "Items out of stock", unavailable);
        }

        // 2. Create order
        decimal orderTotal = cartItems.Sum(c => c.Count * c.UnitPrice);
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
            Total = orderTotal,
            Status = OrderStatus.Submitted
        };

        foreach (var item in cartItems)
        {
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = item.ProductId,
                Count = item.Count,
                UnitPrice = item.UnitPrice
            });
        }

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cartItems);

        await _db.SaveChangesAsync(cancellationToken);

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
