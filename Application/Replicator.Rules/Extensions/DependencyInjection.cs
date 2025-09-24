using Microsoft.Extensions.DependencyInjection;
using Replicator.Rules.Abstractions.Mappers;
using Replicator.Rules.Abstractions.Providers;
using Replicator.Rules.Mappers;
using Replicator.Rules.Providers;

namespace Replicator.Rules.Extensions;

public static class DependencyInjection
{
    /// <summary>
    /// Регистрирует все необходимые сервисы и зависимости для проекта Application. Rules.
    /// </summary>
    /// <param name="services">Коллекция сервисов IServiceCollection.</param>
    /// <returns>Та же коллекция сервисов для возможности цепочных вызовов.</returns>
    public static IServiceCollection AddApplicationRulesServices(this IServiceCollection services)
    {
        // Поставщик контекста регистрируется как Scoped, чтобы кэшировать
        // IAttributeContext в рамках одной операции (например, одного импорта/экспорта).
        services.AddScoped<IAttributeContextProvider, AttributeContextProvider>();

        // Мапперы являются stateless, их можно регистрировать как Singleton для лучшей производительности.
        services.AddSingleton<IAppObjectAttributesMapper, AppObjectAttributesMapper>();
        services.AddSingleton<IAppObjectDefAttributesMapper, AppObjectDefAttributesMapper>();
        services.AddSingleton<IAppObjectDefItemAttributesMapper, AppObjectDefItemAttributesMapper>();
        
        // ВАЖНО: AttributeInterpreter не регистрируется в DI напрямую, так как он stateful
        // (зависит от DefTypes, передаваемого в конструкторе). Он создается вручную 
        // в том коде, который его использует (например, в PreparationExportService), 
        // что делает зависимость от типа операции (Import/Export) явной.

        // MediatR сам найдет хендлеры в этой сборке, если он был зарегистрирован в главном проекте
        // с указанием на сборку Application.Rules. Либо можно добавить сюда:
        // services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}