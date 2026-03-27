using Microsoft.EntityFrameworkCore;
using VatChecker.DataAccess;

namespace VatChecker.API.DBInitialization;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures DbContext for multiple providers based on appsettings.json
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        var dbConfig = configuration.GetSection("Database");
        var provider = dbConfig.GetValue<string>("Provider");
        var connectionString = dbConfig.GetValue<string>("ConnectionString");

        services.AddDbContext<VatCheckerDbContext>(options =>
        {
            switch (provider)
            {
                case "PostgreSQL":
                    options.UseNpgsql(connectionString);
                    break;

                case "MySQL":
                    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                    break;

                default:
                    throw new InvalidOperationException($"Database provider '{provider}' is not supported.");
            }
        });

        return services;
    }
}
