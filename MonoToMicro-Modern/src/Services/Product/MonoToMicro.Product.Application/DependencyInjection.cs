using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Application.Services;

namespace MonoToMicro.Product.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddProductApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        return services;
    }
}
