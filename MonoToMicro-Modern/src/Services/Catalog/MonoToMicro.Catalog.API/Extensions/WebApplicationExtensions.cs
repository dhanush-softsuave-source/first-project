using Microsoft.EntityFrameworkCore;
using MonoToMicro.Catalog.Application.Interfaces;
using MonoToMicro.Catalog.Infrastructure.Persistence;

namespace MonoToMicro.Catalog.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAndStorageAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        await db.Database.EnsureCreatedAsync();

        var blobService = scope.ServiceProvider.GetRequiredService<IBlobStorageService>();
        await blobService.EnsureContainerExistsAsync();
    }
}
