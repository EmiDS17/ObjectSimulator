using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ObjectSimulator.DataAccess;

namespace ObjectSimulator.Factory;

[ExcludeFromCodeCoverage]
public static class ContextSetup
{
    public static IServiceCollection PersistenceServicesFactorySetup(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<DbContext, ObjectSimulatorDbContext>(options =>
        {
            options.UseLazyLoadingProxies();
            options.UseSqlServer(connectionString,
                sqlOptions => sqlOptions.EnableRetryOnFailure()
                        .MigrationsAssembly("ObjectSimulator.DataAccess.Migrations"))
                 .EnableDetailedErrors()
                 .EnableSensitiveDataLogging();
        });

        return services;
    }
}
