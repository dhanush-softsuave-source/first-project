using MonoToMicro.Ordering.Application.Features.Cart;
using MonoToMicro.Ordering.Application.Features.Orders;
using MonoToMicro.Ordering.Domain.Exceptions;

namespace MonoToMicro.Ordering.API.Endpoints;

public record AddCartItemRequest(int ProductId, int Count, decimal UnitPrice);

public static class OrderingEndpoints
{
    public static void MapOrderingEndpoints(this IEndpointRouteBuilder app)
    {
        // --- Cart Endpoints ---
        var cartGroup = app.MapGroup("/api/cart").WithTags("Cart");

        cartGroup.MapGet("/{cartId}", async (string cartId, CartService cartService) =>
        {
            var cart = await cartService.GetCartAsync(cartId);
            return Results.Ok(cart);
        })
        .WithName("GetCart");

        cartGroup.MapPost("/{cartId}/items", async (string cartId, AddCartItemRequest request, CartService cartService) =>
        {
            await cartService.AddItemAsync(new AddCartItemCommand(cartId, request.ProductId, request.Count, request.UnitPrice));
            return Results.Ok(new { Message = "Item added to cart", CartId = cartId, ProductId = request.ProductId });
        })
        .WithName("AddToCart");

        cartGroup.MapDelete("/{cartId}/items/{itemId:int}", async (string cartId, int itemId, CartService cartService) =>
        {
            var removed = await cartService.RemoveItemAsync(cartId, itemId);
            return removed ? Results.Ok(new { Message = "Item removed" }) : Results.NotFound();
        })
        .WithName("RemoveFromCart");

        // --- Order & Checkout Endpoints ---
        var orderGroup = app.MapGroup("/api/orders").WithTags("Orders");

        orderGroup.MapPost("/checkout", async (CheckoutCommand command, OrderService orderService) =>
        {
            try
            {
                var result = await orderService.CheckoutAsync(command);
                if (!result.Success)
                {
                    return Results.BadRequest(new {
                        Error = result.Error,
                        UnavailableItems = result.UnavailableItems
                    });
                }

                return Results.Created($"/api/orders/{result.OrderId}", new
                {
                    OrderId = result.OrderId,
                    Total = result.Total,
                    Status = "Submitted",
                    Message = "Order placed successfully! Inventory deduction published to Service Bus topic."
                });
            }
            catch (EmptyCartException ex)
            {
                return Results.BadRequest(new { Error = ex.Message });
            }
        })
        .WithName("Checkout");

        orderGroup.MapGet("/{id:int}", async (int id, OrderService orderService) =>
        {
            var order = await orderService.GetOrderByIdAsync(id);
            return order is not null ? Results.Ok(order) : Results.NotFound();
        })
        .WithName("GetOrderById");

        orderGroup.MapGet("/user/{username}", async (string username, OrderService orderService) =>
        {
            var orders = await orderService.GetOrdersByUserAsync(username);
            return Results.Ok(orders);
        })
        .WithName("GetOrdersByUser");
    }
}
