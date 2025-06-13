using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObjectSimulator.DataAccess;
using ObjectSimulator.DataAccess.Abstractions;
using ObjectSimulator.DataAccess.Repositories;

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

        services.TryAddScoped<IClassRepository, ClassRepository>();
        services.TryAddScoped<IAccessTypeRepository, AccessTypeRepository>();
        services.TryAddScoped<ISimulatedTypeRepository, SimulatedTypeRepository>();
        services.TryAddScoped<IAttributeRepository, AttributeRepository>();
        services.TryAddScoped<IMethodRepository, MethodRepository>();
        services.TryAddScoped<IAttributeRepository, AttributeRepository>();
        services.TryAddScoped<ISimulatedTypeRepository, SimulatedTypeRepository>();
        services.TryAddScoped<ITransformersRepository, TransformersRepository>();
        services.TryAddScoped<IApiKeyRepository, ApiKeyRepository>();

        return services;
    }
}
