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
        services.TryAddScoped<IClassBuilder, ClassBuilder>();
        services.TryAddScoped<IClassService, ClassService>();
        services.TryAddScoped<IAttributeService, AttributeService>();
        services.TryAddScoped<IInterfaceService, InterfaceService>();
        services.TryAddScoped<IMethodReachabilityValidator, MethodReachabilityValidator>();
        services.TryAddScoped<IMethodConstructionHelper, MethodConstructionHelper>();
        services.TryAddScoped<IMethodFactory, MethodFactory>();
        services.TryAddScoped<IMethodService, MethodService>();
        services.TryAddScoped<ITransformersService, TransformersService>();
        services.TryAddScoped<INamespaceService, NamespaceService>();
        services.TryAddScoped<ISimulatedTypeService, SimulatedTypeService>();
        services.TryAddScoped<IParameterInstanceValidator, ParameterInstanceValidator>();
        services.TryAddScoped<IApiKeyService, ApiKeyService>();

        return services;
    }
}
