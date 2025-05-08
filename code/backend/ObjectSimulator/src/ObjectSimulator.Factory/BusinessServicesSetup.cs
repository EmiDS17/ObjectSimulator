using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObjectSimulator.BusinessLogic;
using ObjectSimulator.BusinessLogic.Abstractions;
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

        services.TryAddScoped<IClassService, ClassService>();
        services.TryAddScoped<IMethodService, MethodService>();
        services.TryAddScoped<IAttributeService, AttributeService>();
        services.TryAddScoped<IClassBuilder, ClassBuilder>();
        services.TryAddScoped<IAttributeService, AttributeService>();
        return services;
    }
}
