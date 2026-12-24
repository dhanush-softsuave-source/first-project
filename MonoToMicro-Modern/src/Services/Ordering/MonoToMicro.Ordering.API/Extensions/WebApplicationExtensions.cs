using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using MonoToMicro.Ordering.Application.Interfaces;
using MonoToMicro.Ordering.Infrastructure.Persistence;

namespace MonoToMicro.Ordering.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
        await db.Database.EnsureCreatedAsync();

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
                Id = options.CartsContainer,
                PartitionKeyPath = "/id",
                DefaultTimeToLive = CartDocument.DefaultTtlSeconds
            });

            logger.LogInformation("Cosmos DB '{Database}' / container '{Container}' is ready.", options.DatabaseName, options.CartsContainer);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not initialize Cosmos DB container '{Container}'. Verify the Cosmos DB Emulator is running at localhost:8081.", options.CartsContainer);
        }
    }
}
