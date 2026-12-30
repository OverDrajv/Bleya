using Microsoft.EntityFrameworkCore;
using Users.Data;
using Users.Services;
using Bleya.Contracts.Identity;
using Users.GrpcServices;

namespace Users.Extensions;

public static class UsersExtensions
{
    public static IServiceCollection ConfigurePersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("UsersDb")));
        
        services.AddScoped<IUserProfileService, UserProfileService>();
        services.AddScoped<IUserPreferencesService, UserPreferencesService>();
        
        return services;
    }
    
    public static IServiceCollection ConfigureGrpcServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddGrpcClient<IdentityGrpc.IdentityGrpcClient>(options =>
        {
            options.Address = new Uri(
                configuration["GrpcSettings:IdentityUrl"]!);
        });

        services.AddScoped<IIdentityGrpcService, IdentityGrpcService>();

        return services;
    }
}