using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Infrastructure.ExternalServices;
using MonoToMicro.Ordering.Infrastructure.Messaging;
using MonoToMicro.Ordering.Infrastructure.Persistence;

namespace MonoToMicro.Ordering.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrderingInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("OrderingConnection") ?? "Data Source=ordering.db";
        services.AddDbContext<OrderingDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IOrderingDbContext>(sp => sp.GetRequiredService<OrderingDbContext>());

        services.AddSingleton<IMessagePublisher, ServiceBusMessagePublisher>();

        var catalogUrl = configuration["Services:CatalogServiceUrl"] ?? "https://localhost:7001";
        services.AddHttpClient<ICatalogServiceClient, CatalogServiceClient>(client =>
        {
            client.BaseAddress = new Uri(catalogUrl);
        });

        return services;
    }
}
