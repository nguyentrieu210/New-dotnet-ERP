using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NewDotnetErp.Infrastructure.Persistence;

namespace NewDotnetErp.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Erp")
            ?? "Host=localhost;Port=5432;Database=new_dotnet_erp;Username=postgres;Password=postgres";

        services.AddDbContext<ErpDbContext>(options => options.UseNpgsql(connectionString));

        return services;
    }
}
