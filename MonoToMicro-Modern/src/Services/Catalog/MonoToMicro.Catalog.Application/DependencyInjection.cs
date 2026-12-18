using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Catalog.Application.Features.Products.Commands;
using MonoToMicro.Catalog.Application.Features.Products.Queries;

namespace MonoToMicro.Catalog.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogApplication(this IServiceCollection services)
    {
        services.AddScoped<GetProductsHandler>();
        services.AddScoped<GetProductByIdHandler>();
        services.AddScoped<CheckStockHandler>();
        services.AddScoped<DeductStockHandler>();

        return services;
    }
}
