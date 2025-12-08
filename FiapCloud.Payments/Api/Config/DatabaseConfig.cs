using FiapCloud.Payments.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace FiapCloud.Payments.Api.Config;

public static class DatabaseConfig
{
    public static IServiceCollection AddDatabaseConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}
