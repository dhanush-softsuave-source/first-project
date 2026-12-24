using Microsoft.Extensions.DependencyInjection;
using MonoToMicro.User.Application.Interfaces;
using MonoToMicro.User.Application.Services;

namespace MonoToMicro.User.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUserApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        return services;
    }
}
