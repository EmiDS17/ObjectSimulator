using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;

namespace ObjectSimulator.WebApi.Configuration;

[ExcludeFromCodeCoverage]
public static class ServicesConfiguration
{
    public static IServiceCollection AddWebApiServices(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAllOrigins",
                builder =>
                {
                    builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
        });

        services.AddHealthChecks();

        // Configura el versionado de la API
        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;             // Usa una versión por defecto si no se especifica
            options.DefaultApiVersion = new ApiVersion(1, 0);               // Versión por defecto: v1.0
            options.ReportApiVersions = true;                               // Agrega headers con las versiones soportadas
            options.ApiVersionReader = new UrlSegmentApiVersionReader();    // Usar versionado en la URL
        });

        return services;
    }
}
