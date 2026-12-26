using Microsoft.EntityFrameworkCore;
using Users.Data;
using Users.Services;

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
        
        return services;
    }
}