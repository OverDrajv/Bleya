using Identity.Data;
using Identity.Entities;
using Identity.Options;
using Identity.Services;
using Microsoft.EntityFrameworkCore;
using Bleya.Contracts.Users;
using Identity.GrpcServices;

public static class IdentityExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("IdentityDb")));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<AppDbContext>();

        services.AddScoped<IIdentityService, IdentityService>();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IAccountService, AccountService>();
        
        return services;
    }
    
    public static IServiceCollection ConfigureGrpcServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddGrpcClient<UsersGrpc.UsersGrpcClient>(options =>
        {
            options.Address = new Uri(
                configuration["GrpcSettings:UsersUrl"]!);
        });

        services.AddScoped<IUsersGrpcService, UsersGrpcService>();

        return services;
    }
    
    
}