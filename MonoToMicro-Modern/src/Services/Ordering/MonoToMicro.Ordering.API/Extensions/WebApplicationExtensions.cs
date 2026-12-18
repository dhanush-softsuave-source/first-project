using MonoToMicro.Ordering.Infrastructure.Persistence;

namespace MonoToMicro.Ordering.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
        await db.Database.EnsureCreatedAsync();
    }
}
