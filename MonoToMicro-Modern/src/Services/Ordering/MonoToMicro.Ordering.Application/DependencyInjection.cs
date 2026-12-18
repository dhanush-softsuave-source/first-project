using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Ordering.Application.Features.Cart;
using MonoToMicro.Ordering.Application.Features.Orders;

namespace MonoToMicro.Ordering.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingApplication(this IServiceCollection services)
    {
        services.AddScoped<CartService>();
        services.AddScoped<OrderService>();

        return services;
    }
}
