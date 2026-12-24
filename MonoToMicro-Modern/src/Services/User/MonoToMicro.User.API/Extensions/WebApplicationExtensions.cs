using Microsoft.EntityFrameworkCore;
using MonoToMicro.User.Infrastructure.Persistence;

namespace MonoToMicro.User.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task InitializeDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<UserDbContext>();
        await db.Database.MigrateAsync();
    }
}
