using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using Mappings;
using MediatR;
using Replicator.Common.Behaviors;
using Replicator.Infrastructure;

namespace Replicator.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddCoreCqrs(this IServiceCollection services)
    {
        var dbContextAssembly = typeof(IReplicatorDbContext).Assembly; 
        
        
        var replicatorAssembly = typeof(Services.ExportService).Assembly;
        var rulesAssembly = typeof(Replicator.Rules.Extensions.DependencyInjection).Assembly;
        
        // services.AddMappings(Assembly.GetExecutingAssembly(), dbContextAssembly);
        // services.AddMappings(
        //     replicatorAssembly,       // Сборка Replicator
        //     rulesAssembly             // Сборка Replicator.Rules
        // );
        //
        // services.AddMediatR(cfg =>
        // {
        //     // Указываем сканировать обе сборки на наличие обработчиков (IRequestHandler)
        //     cfg.RegisterServicesFromAssemblies(replicatorAssembly, rulesAssembly);
        // });
        
        services.AddValidatorsFromAssemblies([replicatorAssembly, rulesAssembly]);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
    
    // Старая перегрузка, которая теперь вызывает новую
    public static IServiceCollection AddMappings(this IServiceCollection services, Assembly applicationAssembly, Assembly dbContextAssembly)
    {
        return services.AddMappings([applicationAssembly], dbContextAssembly);
    }
    
    // Новая перегрузка, принимающая массив
    public static IServiceCollection AddMappings(this IServiceCollection services, IEnumerable<Assembly> applicationAssemblies, Assembly dbContextAssembly)
    {
        services.AddAutoMapper(config =>
        {
            // Для каждой сборки из приложения добавляем ее профиль
            foreach (var appAssembly in applicationAssemblies)
            {
                config.AddProfile(new MappingProfile(appAssembly, dbContextAssembly));
            }
        });
        
        return services;
    }
}