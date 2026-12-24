using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Infrastructure.Notifications;
using MonoToMicro.User.Infrastructure.Persistence;
using MonoToMicro.User.Infrastructure.Repositories;
using MonoToMicro.User.Infrastructure.Security;

namespace MonoToMicro.User.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddUserInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("UserConnection")
            ?? throw new InvalidOperationException("Connection string 'UserConnection' not found.");
        services.AddDbContext<UserDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IEmailSender, DevEmailSender>();
        services.AddSingleton<ISmsSender, DevSmsSender>();

        return services;
    }
}
