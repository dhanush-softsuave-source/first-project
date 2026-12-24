using Microsoft.Azure.Cosmos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MonoToMicro.Product.Application.Interfaces;
using MonoToMicro.Product.Infrastructure.Persistence;
using MonoToMicro.Product.Infrastructure.Repositories;

namespace MonoToMicro.Product.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAndStorageAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
        await db.Database.MigrateAsync();

        var storage = scope.ServiceProvider.GetRequiredService<IImageStorageService>();
        await storage.EnsureContainerExistsAsync();

        var cosmosClient = scope.ServiceProvider.GetService<CosmosClient>();
        if (cosmosClient is null)
            return;

        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("CosmosStartup");
        var options = scope.ServiceProvider.GetRequiredService<IOptions<CosmosOptions>>().Value;

        try
        {
            var dbResponse = await cosmosClient.CreateDatabaseIfNotExistsAsync(options.DatabaseName);
            await dbResponse.Database.CreateContainerIfNotExistsAsync(new ContainerProperties
            {
                Id = options.SpecsContainer,
                PartitionKeyPath = "/categoryId"
            });

            logger.LogInformation("Cosmos DB '{Database}' / container '{Container}' is ready.", options.DatabaseName, options.SpecsContainer);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not initialize Cosmos DB container '{Container}'. Verify the Cosmos DB Emulator is running at localhost:8081.", options.SpecsContainer);
        }
    }
}
