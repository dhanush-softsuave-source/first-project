using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Infrastructure.Persistence;
using MonoToMicro.Product.Infrastructure.Repositories;
using MonoToMicro.Product.Infrastructure.Storage;

namespace MonoToMicro.Product.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddProductInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ProductConnection")
            ?? throw new InvalidOperationException("Connection string 'ProductConnection' not found.");
        services.AddDbContext<ProductDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddSingleton<IImageStorageService, LocalImageStorageService>();

        var cosmosSection = configuration.GetSection(CosmosOptions.SectionName);
        var cosmosOptions = new CosmosOptions
        {
            Enabled = bool.TryParse(cosmosSection["Enabled"], out var enabled) && enabled,
            ConnectionString = cosmosSection["ConnectionString"] ?? string.Empty,
            DatabaseName = cosmosSection["DatabaseName"] ?? "partsunlimited",
            SpecsContainer = cosmosSection["SpecsContainer"] ?? "product-specs",
            UseLocalEmulator = bool.TryParse(cosmosSection["UseLocalEmulator"], out var useEmulator) && useEmulator
        };

        services.Configure<CosmosOptions>(opts =>
        {
            opts.Enabled = cosmosOptions.Enabled;
            opts.ConnectionString = cosmosOptions.ConnectionString;
            opts.DatabaseName = cosmosOptions.DatabaseName;
            opts.SpecsContainer = cosmosOptions.SpecsContainer;
            opts.UseLocalEmulator = cosmosOptions.UseLocalEmulator;
        });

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

            services.AddScoped<IProductSpecRepository, CosmosProductSpecRepository>();
        }
        else
        {
            services.AddScoped<IProductSpecRepository, ProductSpecRepository>();
        }

        return services;
    }
}
