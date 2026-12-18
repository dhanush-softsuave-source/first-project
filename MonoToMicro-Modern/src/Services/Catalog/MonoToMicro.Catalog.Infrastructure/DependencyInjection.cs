using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Catalog.Infrastructure.Messaging;
using MonoToMicro.Catalog.Infrastructure.Persistence;
using MonoToMicro.Catalog.Infrastructure.Storage;

namespace MonoToMicro.Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CatalogConnection") ?? "Data Source=catalog.db";
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<ICatalogDbContext>(sp => sp.GetRequiredService<CatalogDbContext>());

        services.AddSingleton<IBlobStorageService, AzureBlobStorageService>();
        services.AddHostedService<OrderPlacedServiceBusConsumer>();

        return services;
    }
}
