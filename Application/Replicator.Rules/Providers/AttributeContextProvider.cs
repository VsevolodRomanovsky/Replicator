using Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using Replicator.Rules.Abstractions.Context;
using Replicator.Rules.Abstractions.Factories;
using Replicator.Rules.Abstractions.Mappers;
using Replicator.Rules.Abstractions.Providers;
using Replicator.Rules.Features.GetCombinedAttributes;

namespace Replicator.Rules.Providers;

/// <summary>
/// Реализация <see cref="IAttributeContextProvider"/>.
/// Получает "сырые" данные через MediatR, преобразует их с помощью мапперов
/// и делегирует создание экземпляра IAttributeContext фабрике.
/// Кэширует созданный контекст в рамках своего жизненного цикла (scope).
/// </summary>
public class AttributeContextProvider(
    IMediator mediator,
    IAttributeContextFactory attributeContextFactory, // <--- ИНЪЕКЦИЯ ВАШЕЙ ФАБРИКИ
    IAppObjectAttributesMapper appObjectAttributesMapper,
    IAppObjectDefAttributesMapper appObjectDefAttributesMapper,
    IAppObjectDefItemAttributesMapper appObjectDefItemAttributesMapper,
    ILogger<AttributeContextProvider> logger) : IAttributeContextProvider
{
    private IAttributeContext? _cachedContext;

    public async Task<IAttributeContext> GetAttributeContextAsync(DefTypes defType, CancellationToken cancellationToken)
    {
        // Если контекст уже был создан для этого scope, возвращаем его.
        if (_cachedContext != null)
        {
            logger.LogDebug("Returning cached AttributeContext.");
            return _cachedContext;
        }

        try
        {
            logger.LogInformation("Creating new AttributeContext for DefType: {DefType}.", defType);

            // 1. Получаем "сырые" DTO через MediatR
            var query = new GetCombinedAppAttributesQuery { DefType = (int)defType };
            var attributesResponse = await mediator.Send(query, cancellationToken);

            // 2. Преобразуем DTO в доменные модели атрибутов
            var appObjectAttributes = appObjectAttributesMapper.Map(attributesResponse.AppObjectAttributes);
            var appObjectDefAttributes = appObjectDefAttributesMapper.Map(attributesResponse.AppObjectDefAttributes);
            var appObjectDefItemAttributes = appObjectDefItemAttributesMapper.Map(attributesResponse.AppObjectDefItemAttributes);
            
            // 3. Сортируем правила - это важная бизнес-логика из старого AttributeService
            var sortedAttributes = appObjectDefAttributes.Attributes
                ?.OrderBy(attr => attr.Order)
                .ToList() ?? new();

            var sortedDefAttributes = appObjectDefAttributes with { Attributes = sortedAttributes };

            // 4. Используем ВНЕШНЮЮ ФАБРИКУ для создания экземпляра IAttributeContext
            // Это позволяет слою Application не знать о конкретной реализации AttributeContext.
            _cachedContext = attributeContextFactory.Create(
                appObjectAttributes, 
                sortedDefAttributes, 
                appObjectDefItemAttributes
            );
            
            logger.LogInformation("AttributeContext successfully created and cached.");
            
            return _cachedContext;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create AttributeContext for DefType {DefType}", defType);
            throw;
        }
    }
}