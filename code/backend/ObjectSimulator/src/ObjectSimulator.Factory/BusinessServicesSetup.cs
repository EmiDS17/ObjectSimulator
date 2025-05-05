using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObjectSimulator.Domain.Dtos;
using ObjectSimulator.Domain.Entities;

namespace ObjectSimulator.Factory;

[ExcludeFromCodeCoverage]
public static class BusinessServicesSetup
{
    public static IServiceCollection BusinessServicesFactorySetup(this IServiceCollection services)
    {
        services.TryAddSingleton<Func<Class, ClassDto>>(Class.ToDto);
        services.TryAddSingleton<Func<ClassDto, Class>>(Class.FromDto);
        return services;
    }
}
