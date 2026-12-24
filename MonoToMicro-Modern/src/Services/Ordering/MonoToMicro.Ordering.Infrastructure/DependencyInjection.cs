using Microsoft.Azure.Cosmos;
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

        services.Configure<CosmosOptions>(configuration.GetSection(CosmosOptions.SectionName));
        var cosmosOptions = configuration.GetSection(CosmosOptions.SectionName).Get<CosmosOptions>() ?? new CosmosOptions();

        if (cosmosOptions.Enabled && !string.IsNullOrWhiteSpace(cosmosOptions.ConnectionString))
        {
            services.AddSingleton(_ =>
            {
                var clientOptions = new CosmosClientOptions
                {
                    ConnectionMode = ConnectionMode.Gateway,
                    Serializer = new CosmosSystemTextJsonSerializer()
                };

                if (cosmosOptions.UseLocalEmulator)
                {
                    clientOptions.LimitToEndpoint = true;
                    clientOptions.HttpClientFactory = () => new HttpClient(new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
                    });
                }

                return new CosmosClient(cosmosOptions.ConnectionString, clientOptions);
            });

            services.AddScoped<ICartRepository, CosmosCartRepository>();
        }
        else
        {
            services.AddScoped<ICartRepository, EfCartRepository>();
        }

        services.AddSingleton<IMessagePublisher, ServiceBusMessagePublisher>();

        var catalogUrl = configuration["Services:CatalogServiceUrl"] ?? "https://localhost:7400";
        services.AddHttpClient<ICatalogServiceClient, CatalogServiceClient>(client =>
        {
            client.BaseAddress = new Uri(catalogUrl);
        });

        return services;
    }
}
