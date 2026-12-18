using MonoToMicro.Ordering.Domain.Entities;
using Xunit;

namespace Ordering.UnitTests;

public class CartItemTests
{
    [Fact]
    public void CartItem_Initialization_ShouldSetProperties()
    {
        var item = new CartItem
        {
            Id = 1,
            CartId = "cart-123",
            ProductId = 5,
            Count = 2,
            UnitPrice = 29.99m
        };

        Assert.Equal("cart-123", item.CartId);
        Assert.Equal(5, item.ProductId);
        Assert.Equal(2, item.Count);
        Assert.Equal(29.99m, item.UnitPrice);
    }
}
