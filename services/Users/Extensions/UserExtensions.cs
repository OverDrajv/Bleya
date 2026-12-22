using Microsoft.EntityFrameworkCore;
using Users.Data;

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
        

        return services;
    }
}