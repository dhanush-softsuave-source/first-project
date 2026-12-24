using MonoToMicro.Ordering.Application.Interfaces;

namespace MonoToMicro.Ordering.Application.Features.Cart;

public record AddCartItemCommand(string CartId, int ProductId, int Count, decimal UnitPrice, string? ExpectedETag = null);
public record CartDto(string CartId, List<CartLineItem> Items, decimal SubTotal, string? ETag, DateTime? ExpiresAtUtc);

public class CartService
{
    private readonly ICartRepository _cartRepository;

    public CartService(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task<CartDto> GetCartAsync(string cartId, CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetAsync(cartId, cancellationToken);
        if (cart is null)
            return new CartDto(cartId, [], 0m, null, null);

        var total = cart.Items.Sum(i => i.Count * i.UnitPrice);
        return new CartDto(cart.Id, cart.Items, total, cart.ETag, cart.ExpiresAtUtc);
    }

    public async Task<CartDto> AddItemAsync(AddCartItemCommand command, CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetAsync(command.CartId, cancellationToken)
            ?? new CartDocument { Id = command.CartId };

        var expectedETag = command.ExpectedETag ?? (string.IsNullOrEmpty(cart.ETag) ? null : cart.ETag);
        var existingIndex = cart.Items.FindIndex(i => i.ProductId == command.ProductId);

        if (existingIndex >= 0)
        {
            var existing = cart.Items[existingIndex];
            cart.Items[existingIndex] = existing with
            {
                Count = existing.Count + command.Count,
                UnitPrice = command.UnitPrice
            };
        }
        else
        {
            cart.Items.Add(new CartLineItem(command.ProductId, command.Count, command.UnitPrice, DateTime.UtcNow));
        }

        var saved = await _cartRepository.UpsertAsync(cart, expectedETag, cancellationToken);
        return new CartDto(saved.Id, saved.Items, saved.Items.Sum(i => i.Count * i.UnitPrice), saved.ETag, saved.ExpiresAtUtc);
    }

    public async Task<bool> RemoveItemAsync(string cartId, int productId, string? expectedETag = null, CancellationToken cancellationToken = default)
    {
        var cart = await _cartRepository.GetAsync(cartId, cancellationToken);
        if (cart is null)
            return false;

        var removed = cart.Items.RemoveAll(i => i.ProductId == productId);
        if (removed == 0)
            return false;

        var tag = expectedETag ?? (string.IsNullOrEmpty(cart.ETag) ? null : cart.ETag);
        await _cartRepository.UpsertAsync(cart, tag, cancellationToken);
        return true;
    }
}
