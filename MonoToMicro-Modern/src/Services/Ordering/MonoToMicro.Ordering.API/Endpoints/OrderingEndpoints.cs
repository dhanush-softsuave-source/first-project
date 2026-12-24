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

        cartGroup.MapPost("/{cartId}/items", async (string cartId, AddCartItemRequest request, HttpRequest httpRequest, CartService cartService) =>
        {
            try
            {
                var ifMatch = httpRequest.Headers.IfMatch.FirstOrDefault()?.Trim('"');
                var cart = await cartService.AddItemAsync(new AddCartItemCommand(cartId, request.ProductId, request.Count, request.UnitPrice, ifMatch));
                return Results.Ok(cart);
            }
            catch (CartConcurrencyException ex)
            {
                return Results.Conflict(new { Error = ex.Message });
            }
        })
        .WithName("AddToCart");

        cartGroup.MapDelete("/{cartId}/items/{productId:int}", async (string cartId, int productId, HttpRequest httpRequest, CartService cartService) =>
        {
            try
            {
                var ifMatch = httpRequest.Headers.IfMatch.FirstOrDefault()?.Trim('"');
                var removed = await cartService.RemoveItemAsync(cartId, productId, ifMatch);
                return removed ? Results.Ok(new { Message = "Item removed" }) : Results.NotFound();
            }
            catch (CartConcurrencyException ex)
            {
                return Results.Conflict(new { Error = ex.Message });
            }
        })
        .WithName("RemoveFromCart");

        // --- Order & Checkout Endpoints ---
        var orderGroup = app.MapGroup("/api/orders").WithTags("Orders");

        orderGroup.MapPost("/checkout", async (CheckoutCommand command, OrderService orderService) =>
        {
            try
            {
                var result = await orderService.CheckoutAsync(command);
                if (result.IsServiceUnavailable)
                {
                    return Results.Json(new { Error = result.Error }, statusCode: StatusCodes.Status503ServiceUnavailable);
                }

                if (!result.Success)
                {
                    return Results.BadRequest(new
                    {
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
