using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Mappings.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddMappings(this IServiceCollection services, Assembly applicationAssembly, Assembly dbContextAssembly)
    {
        services.AddAutoMapper(config =>
        {
            config.AddProfile(new MappingProfile(applicationAssembly, dbContextAssembly));
        });
        
        return services;
    }
}