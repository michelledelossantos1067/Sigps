using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application.Common.Mappings;

public static class MapsterConfig
{
    public static IServiceCollection AddMapsterConfiguration(
        this IServiceCollection services, params Assembly[] assemblies)
    {
        var config = TypeAdapterConfig.GlobalSettings;

        // Escanea todas las clases IRegister (perfiles) en los assemblies indicados
        config.Scan(assemblies);

        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        return services;
    }
}