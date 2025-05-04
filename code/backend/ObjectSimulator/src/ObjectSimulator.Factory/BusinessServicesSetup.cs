using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.DependencyInjection.Extensions;
//using ObjectSimulator.BusinessLogic.Abstractions;
//using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Factory;

[ExcludeFromCodeCoverage]
public static class BusinessServicesSetup
{
    public static IServiceCollection BusinessServicesFactorySetup(this IServiceCollection services)
    {
        // services.TryAddScoped<IBaseService<SimulatedType>, SimulatedTypeService>();

        return services;
    }
}
