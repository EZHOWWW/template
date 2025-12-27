using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Services;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationCore(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IAdminService, AdminService>();

        return services;
    }
}
