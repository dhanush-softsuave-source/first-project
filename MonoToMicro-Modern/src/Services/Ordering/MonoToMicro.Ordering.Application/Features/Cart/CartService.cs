using Microsoft.EntityFrameworkCore;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Domain.Entities;

namespace MonoToMicro.Ordering.Application.Features.Cart;

public record AddCartItemCommand(string CartId, int ProductId, int Count, decimal UnitPrice);
public record CartDto(string CartId, List<CartItem> Items, decimal SubTotal);

public class CartService
{
    private readonly IOrderingDbContext _db;

    public CartService(IOrderingDbContext db)
    {
        _db = db;
    }

    public async Task<CartDto> GetCartAsync(string cartId, CancellationToken cancellationToken = default)
    {
        var items = await _db.CartItems.AsNoTracking()
            .Where(c => c.CartId == cartId)
            .ToListAsync(cancellationToken);

        var total = items.Sum(i => i.Count * i.UnitPrice);
        return new CartDto(cartId, items, total);
    }

    public async Task AddItemAsync(AddCartItemCommand command, CancellationToken cancellationToken = default)
    {
        var existingItem = await _db.CartItems
            .FirstOrDefaultAsync(c => c.CartId == command.CartId && c.ProductId == command.ProductId, cancellationToken);

        if (existingItem != null)
        {
            existingItem.Count += command.Count;
        }
        else
        {
            _db.CartItems.Add(new CartItem
            {
                CartId = command.CartId,
                ProductId = command.ProductId,
                Count = command.Count,
                UnitPrice = command.UnitPrice,
                DateCreated = DateTime.UtcNow
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RemoveItemAsync(string cartId, int itemId, CancellationToken cancellationToken = default)
    {
        var item = await _db.CartItems.FirstOrDefaultAsync(c => c.CartId == cartId && c.Id == itemId, cancellationToken);
        if (item == null)
            return false;

        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync(cancellationToken);
        return true;
    }
}
