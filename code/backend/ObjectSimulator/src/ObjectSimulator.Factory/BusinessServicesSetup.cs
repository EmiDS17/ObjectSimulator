using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObjectSimulator.BusinessLogic;
using ObjectSimulator.BusinessLogic.Abstractions;

namespace ObjectSimulator.Factory;

[ExcludeFromCodeCoverage]
public static class BusinessServicesSetup
{
    public static IServiceCollection BusinessServicesFactorySetup(this IServiceCollection services)
    {
        services.TryAddScoped<IClassService, ClassService>();
        services.TryAddScoped<IMethodService, MethodService>();
        services.TryAddScoped<IAttributeService, AttributeService>();
        services.TryAddScoped<IClassBuilder, ClassBuilder>();
        services.TryAddScoped<IAttributeService, AttributeService>();
        services.TryAddScoped<ITransformersService, TransformersService>();
        services.TryAddScoped<IApiKeyService, ApiKeyService>();
        return services;
    }
}
